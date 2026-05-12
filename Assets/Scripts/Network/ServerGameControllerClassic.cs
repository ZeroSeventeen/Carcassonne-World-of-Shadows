using System.Collections.Generic;
using System.Linq;
using GameCore;
using Mirror;
using UnityEngine;

public class ServerGameControllerClassic : ServerGameControllerBase
{
    public static ServerGameControllerClassic Instance { get; private set; }

    private GameCoreProvider _gameCore;

    protected override System.Type ClientControllerType => typeof(ClientGameControllerClassic);

    protected bool exitInProcess = false;

    public override void OnStartServer()
    {
        base.OnStartServer();

        if (Instance != null && Instance != this)
        {
            return;
        }

        Instance = this;
    }

    public override void OnStopServer()
    {
        if (Instance == this)
            Instance = null;

        base.OnStopServer();
    }

    #region Init / clear GameCore

    [Server]
    protected override void InitGameCoreWithPlayers()
    {
        if (_gameCoreInitialized)
        {
            return;
        }

        if (PlayersConfigHolder.Players == null || PlayersConfigHolder.Players.Count == 0)
        {
            return;
        }

        _gameCoreInitialized = true;

        RenumberPlayerIds();
        var players = PlayersConfigHolder.Players.ToList();

        _gameCore = new GameCoreProvider();

        _gameCore.SetupPlayers(players);

        RpcSetupPlayersOnClients(players.ToArray());

        SetupGameCoreEvents();

        _gameCore.InvokeNextCard();
        _gameCore.InvokeNextPlayer();
    }

    protected override void ClearGameCoreOnStopServer()
    {
        TearDownGameCoreEvents();

        if (_gameCore != null)
        {
            _gameCore.ClearGame();
        }

        _gameCore = null;
        _gameCoreInitialized = false;
        exitInProcess = false;
    }

    #endregion

    #region Players registration facade

    [Server]
    public void RegisterPlayersFromClient(NetworkConnectionToClient conn, PlayerCreationData[] players)
    {
        RegisterPlayersInternal(conn, players);
    }

    [Server]
    public void RegisterEmptyDevice(NetworkConnectionToClient conn)
    {
        RegisterEmptyDeviceInternal(conn);
    }

    #endregion

    #region RPC: setup players on clients

    [ClientRpc]
    private void RpcSetupPlayersOnClients(PlayerCreationData[] players)
    {
        var ui = Object.FindObjectOfType<UIProvider>();
        if (ui == null)
        {
            return;
        }

        var list = players.ToList();
        ui.SetupPlayers(list);
    }

    #endregion

    #region Commands entry points (from ClientGameControllerClassic)

    [Server]
    public void RotateCard()
    {
        _gameCore?.RotateCurrentTile();
    }

    [Server]
    public void TryPlaceTile(Position pos)
    {
        _gameCore?.TryPlaceTile(pos);
    }

    [Server]
    public void SelectObject(string id, Cell[] cells)
    {
        _gameCore?.SelectObject(id, cells);
    }

    [Server]
    public void FinishTurn()
    {
        _gameCore?.FinishTurn();
    }

    [Server]
    public void ActivateSuitableHighlighting()
    {
        _gameCore?.ActivateSuitableHighlighting();
    }

    [Server]
    public void RestartGame()
    {
        if (_gameCore == null)
        {
            return;
        }

        _gameCore.Restart();
    }

    [Server]
    public void ExitToMenu()
    {
        _gameCore?.Exit();
    }

    [Server]
    public void RemovePlayer(int playerId)
    {
        _gameCore?.RemovePlayer(playerId);
    }

    [Server]
    public void ForceGameFinish()
    {
        _gameCore?.ForceGameFinish();
    }

    [Server]
    public void HandleExitAllToMenuRequest()
    {
        if (_gameCore != null)
        {
            _gameCore.ClearGame();
        }

        exitInProcess = true;
        CarcassonneNetworkManager.Instance.IsExitInProcess = true;

        RpcExitAllToMainMenu();
    }

    [Server]
    public void TrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        _gameCore?.TrySetDemiSpectator(playerId, isDemiSpectator);
    }

    #endregion

    #region RemoveAllPlayersOfDevice override

    [Server]
    protected override void RemovePlayerFromGameCore(int playerId)
    {
        _gameCore?.RemovePlayer(playerId);
    }

    #endregion

    #region GameCore events → RPC (classic UI)

    private void SetupGameCoreEvents()
    {
        if (_gameCore == null) return;

        _gameCore.OnHighlightSmall += HandleHighlightSmall;
        _gameCore.OnHighlightBig += HandleHighlightBig;
        _gameCore.OnTilePlaced += HandleTilePlaced;
        _gameCore.OnNextCardChanged += HandleNextCardChanged;
        _gameCore.OnSelectFromObjects += HandleSelectFromObjects;
        _gameCore.OnChipEmplaced += HandleChipEmplaced;
        _gameCore.OnChipReturned += HandleChipReturned;
        _gameCore.OnPlayerScoreChanged += HandlePlayerScoreChanged;
        _gameCore.OnPlayerFreeChipsNumberChanged += HandlePlayerFreeChipsNumberChanged;
        _gameCore.OnCurrentPlayerChanged += HandleCurrentPlayerChanged;
        _gameCore.OnLogRegistered += HandleLogRegistered;
        _gameCore.OnActiveCardsCountChanged += HandleActiveCardsCountChanged;
        _gameCore.OnGameFinished += HandleGameFinished;
        _gameCore.OnGameRestarted += HandleGameRestarted;
        _gameCore.OnRemovedPlayer += HandleRemovedPlayer;
        _gameCore.OnSetDemiSpectator += HandleSetDemiSpectator;
        _gameCore.OnShouldExit += HandleShouldExit;
    }

    private void TearDownGameCoreEvents()
    {
        if (_gameCore == null) return;

        _gameCore.OnHighlightSmall -= HandleHighlightSmall;
        _gameCore.OnHighlightBig -= HandleHighlightBig;
        _gameCore.OnTilePlaced -= HandleTilePlaced;
        _gameCore.OnNextCardChanged -= HandleNextCardChanged;
        _gameCore.OnSelectFromObjects -= HandleSelectFromObjects;
        _gameCore.OnChipEmplaced -= HandleChipEmplaced;
        _gameCore.OnChipReturned -= HandleChipReturned;
        _gameCore.OnPlayerScoreChanged -= HandlePlayerScoreChanged;
        _gameCore.OnPlayerFreeChipsNumberChanged -= HandlePlayerFreeChipsNumberChanged;
        _gameCore.OnCurrentPlayerChanged -= HandleCurrentPlayerChanged;
        _gameCore.OnLogRegistered -= HandleLogRegistered;
        _gameCore.OnActiveCardsCountChanged -= HandleActiveCardsCountChanged;
        _gameCore.OnGameFinished -= HandleGameFinished;
        _gameCore.OnGameRestarted -= HandleGameRestarted;
        _gameCore.OnRemovedPlayer -= HandleRemovedPlayer;
        _gameCore.OnSetDemiSpectator -= HandleSetDemiSpectator;
        _gameCore.OnShouldExit -= HandleShouldExit;
    }

    [Server]
    private void HandleShouldExit()
    {
        exitInProcess = true;
        CarcassonneNetworkManager.Instance.IsExitInProcess = true;
        RpcExitAllToMainMenu();
    }

    [ClientRpc]
    private void RpcExitAllToMainMenu()
    {
        ClientDisconnectState.SetReason(DisconnectReason.ExitToMenu);
        NavigationManager.ToMainMenu();
    }

    [Server]
    private void HandleHighlightSmall(IEnumerable<Position> positions, HighlighterModel hl, int objId)
    {
        var posArray = positions.ToArray();

        if (hl is SharedHighlighterModel)
        {
            var dto = NetworkDtoConverter.ToDto(hl as SharedHighlighterModel);
            RpcHighlightSmall(posArray, dto, objId);
        }
        else
        {
            var dto = NetworkDtoConverter.ToDto(hl);
            RpcHighlightSmall(posArray, dto, objId);
        }
    }

    [ClientRpc]
    private void RpcHighlightSmall(Position[] positions, HighlighterDto hlDto, int objId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        var hl = NetworkDtoConverter.FromDto(hlDto);
        ui.UpdateHighlighting(positions, hl, objId);
    }

    [ClientRpc]
    private void RpcHighlightSmall(Position[] positions, SharedHighlighterDto hlDto, int objId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        var hl = NetworkDtoConverter.FromDto(hlDto);
        ui.UpdateHighlighting(positions, hl, objId);
    }

    [Server]
    private void HandleHighlightBig(IEnumerable<Position> positions, HighlighterModel hl)
    {
        var posArray = positions.ToArray();
        var dto = NetworkDtoConverter.ToDto(hl);

        RpcHighlightBig(posArray, dto);
    }

    [ClientRpc]
    private void RpcHighlightBig(Position[] positions, HighlighterDto hlDto)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        var hl = new HighlighterModel(hlDto.Type, hlDto.Class);
        ui.HighlightBig(positions, hl);
    }

    [Server]
    private void HandleTilePlaced(int id, Position pos, int rotationStage)
    {
        RpcTilePlaced(id, pos, rotationStage);
    }

    [ClientRpc]
    private void RpcTilePlaced(int id, Position pos, int rotationStage)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.EmplaceTile(id, pos, rotationStage);
    }

    [Server]
    private void HandleNextCardChanged(int id)
    {
        RpcNextCardChanged(id);
    }

    [ClientRpc]
    private void RpcNextCardChanged(int id)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.ChangeNextCard(id);
    }

    [Server]
    private void HandleSelectFromObjects(List<(string, IEnumerable<Cell>)> objects)
    {
        var dtoArray = NetworkDtoConverter.ToDto(objects);
        RpcSelectFromObjects(dtoArray);
    }

    [ClientRpc]
    private void RpcSelectFromObjects(ObjectOptionDto[] options)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        var list = options.FromDto();
        ui.SelectFromObjects(list);
    }

    [Server]
    private void HandleChipEmplaced(string chipId, Cell cell, bool field)
    {
        RpcChipEmplaced(chipId, cell, field);
    }

    [ClientRpc]
    private void RpcChipEmplaced(string chipId, Cell cell, bool field)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.EmplaceChip(chipId, cell, field);
    }

    [Server]
    private void HandleChipReturned(string chipId)
    {
        RpcChipReturned(chipId);
    }

    [ClientRpc]
    private void RpcChipReturned(string chipId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.ReturnChip(chipId);
    }

    [Server]
    private void HandlePlayerScoreChanged(int playerId, int score)
    {
        RpcPlayerScoreChanged(playerId, score);
    }

    [ClientRpc]
    private void RpcPlayerScoreChanged(int playerId, int score)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.PlayerScoreChanged(playerId, score);
    }

    [Server]
    private void HandlePlayerFreeChipsNumberChanged(int playerId, int freeChips)
    {
        RpcPlayerFreeChipsNumberChanged(playerId, freeChips);
    }

    [ClientRpc]
    private void RpcPlayerFreeChipsNumberChanged(int playerId, int freeChips)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.PlayerFreeChipsNumberChanged(playerId, freeChips);
    }

    [Server]
    private void HandleCurrentPlayerChanged(int playerId, int deviceId)
    {
        RpcCurrentPlayerChanged(playerId, deviceId);
    }

    [ClientRpc]
    private void RpcCurrentPlayerChanged(int playerId, int deviceId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.CurrentPlayerChanged(playerId, deviceId);
    }

    [Server]
    private void HandleLogRegistered(string log)
    {
        RpcLogRegistered(log);
    }

    [ClientRpc]
    private void RpcLogRegistered(string log)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.RegisterLog(log);
    }

    [Server]
    private void HandleActiveCardsCountChanged(string stats)
    {
        RpcActiveCardsCountChanged(stats);
    }

    [ClientRpc]
    private void RpcActiveCardsCountChanged(string stats)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.ChangeActiveCardsCount(stats);
    }

    [Server]
    private void HandleGameFinished(Dictionary<int, (string, int)> results)
    {
        var dtoArray = results.ToDto();
        RpcGameFinished(dtoArray);
    }

    [ClientRpc]
    private void RpcGameFinished(PlayerScoreEntryDto[] results)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        var dict = results.FromDto();
        ui.FinishGame(dict);
    }

    [Server]
    private void HandleGameRestarted()
    {
        RpcGameRestarted();
    }

    [ClientRpc]
    private void RpcGameRestarted()
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null) return;

        ui.HandleGameRestarted();
    }

    [Server]
    private void HandleRemovedPlayer(int playerId)
    {
        RpcRemovedPlayer(playerId);
    }

    [ClientRpc]
    private void RpcRemovedPlayer(int playerId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null)
        {
            return;
        }

        ui.RemovePlayer(playerId);
    }

    [Server]
    private void HandleSetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        RpcSetDemiSpectator(playerId, isDemiSpectator);
    }

    [ClientRpc]
    private void RpcSetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProvider>();
        if (ui == null)
        {
            return;
        }

        ui.SetDemiSpectator(playerId, isDemiSpectator);
    }

    [Server]
    public void HandleReturnToMenuRequest()
    {
        if (_gameCore != null)
        {
            _gameCore.ClearGame();
        }

        exitInProcess = true;
        CarcassonneNetworkManager.Instance.IsExitInProcess = true;

        RpcExitAllToMainMenu();
    }

    #endregion
}
