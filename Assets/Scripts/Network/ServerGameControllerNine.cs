using System.Collections.Generic;
using System.Linq;
using GameCore;
using GameCore.Nine;
using Mirror;
using UnityEngine;

public class ServerGameControllerNine : ServerGameControllerBase
{
    public static ServerGameControllerNine Instance { get; private set; }

    private GameCoreProviderNine _gameCore;

    protected override System.Type ClientControllerType => typeof(ClientGameControllerNine);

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

    #region Init / clear GameCoreNine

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

        _gameCore = new GameCoreProviderNine();
        _gameCore.SetRandomRate(LobbyGameModeHolder.RandomRate);

        SetupGameCoreEvents();

        _gameCore.SetupPlayers(players);

        RpcSetupPlayersOnClients(players.ToArray());
    }

    protected override void ClearGameCoreOnStopServer()
    {
        if (_gameCore != null)
        {
            _gameCore.ClearGame();
        }

        TearDownGameCoreEvents();
        _gameCore = null;
        _gameCoreInitialized = false;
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
        var ui = Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        var list = players.ToList();
        ui.SetupPlayers(list);
    }

    #endregion

    #region Commands entry points (from ClientGameControllerNine)

    [Server]
    public void CheckReport(Dictionary<Position, (int, int)> fieldConfig, int playerId)
    {
        _gameCore?.CheckReport(fieldConfig, playerId);
    }

    [Server]
    public void RestartGame()
    {
        if (_gameCore == null)
        {
            return;
        }

        _gameCore.RestartGame();
    }

    [Server]
    public void ClearGame()
    {
        if (_gameCore == null)
        {
            return;
        }

        _gameCore.ClearGame();
    }

    [Server]
    public void RemovePlayer(int playerId)
    {
        _gameCore?.RemovePlayer(playerId);
    }

    [Server]
    public void TrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        _gameCore?.TrySetDemiSpectator(playerId, isDemiSpectator);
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

        var nm = NetworkManager.singleton as CarcassonneNetworkManager;
        if (nm != null)
        {
            nm.IsExitInProcess = true;
        }

        RpcExitAllToMainMenuNine();
    }

    [ClientRpc]
    private void RpcExitAllToMainMenuNine()
    {
        ClientDisconnectState.SetReason(DisconnectReason.ExitToMenu);
        NavigationManager.ToMainMenu();
    }

    #endregion

    #region RemoveAllPlayersOfDevice override

    [Server]
    protected override void RemovePlayerFromGameCore(int playerId)
    {
        _gameCore?.RemovePlayer(playerId);
    }

    [Server]
    public override void HandleDeviceDisconnect(int deviceId)
    {
        RemoveAllPlayersOfDevice(deviceId);

        if (_expectedDevices > 0)
        {
            _expectedDevices--;
        }

        TryInitGameCoreWhenReady();
    }

    #endregion

    #region GameCoreNine events -> RPC

    private void SetupGameCoreEvents()
    {
        if (_gameCore == null) return;

        _gameCore.OnSetCardsForPlayer += HandleSetCardsForPlayer;
        _gameCore.OnReportAccepted += HandleReportAccepted;
        _gameCore.OnReportRejected += HandleReportRejected;
        _gameCore.OnGameFinished += HandleGameFinished;
        _gameCore.OnGameRestarted += HandleGameRestarted;
        _gameCore.OnGameCleared += HandleGameCleared;
        _gameCore.OnRemovedPlayer += HandleRemovedPlayer;
        _gameCore.OnSetDemiSpectator += HandleSetDemiSpectator;
    }

    private void TearDownGameCoreEvents()
    {
        if (_gameCore == null) return;

        _gameCore.OnSetCardsForPlayer -= HandleSetCardsForPlayer;
        _gameCore.OnReportAccepted -= HandleReportAccepted;
        _gameCore.OnReportRejected -= HandleReportRejected;
        _gameCore.OnGameFinished -= HandleGameFinished;
        _gameCore.OnGameRestarted -= HandleGameRestarted;
        _gameCore.OnGameCleared -= HandleGameCleared;
        _gameCore.OnRemovedPlayer -= HandleRemovedPlayer;
        _gameCore.OnSetDemiSpectator -= HandleSetDemiSpectator;
    }

    #endregion

    #region GameCoreNine events -> Rpc

    [Server]
    private void HandleSetCardsForPlayer(int playerId, int[] cards)
    {
        RpcSetCardsForPlayer(playerId, cards);
    }

    [ClientRpc]
    private void RpcSetCardsForPlayer(int playerId, int[] cards)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.SetCardsForPlayer(playerId, cards);
    }

    [Server]
    private void HandleReportAccepted(int id, int score)
    {
        RpcReportAccepted(id, score);
    }

    [ClientRpc]
    private void RpcReportAccepted(int id, int score)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.HandleAccept(id, score);
    }

    [Server]
    private void HandleReportRejected(int id, string message)
    {
        RpcReportRejected(id, message);
    }

    [ClientRpc]
    private void RpcReportRejected(int id, string message)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.ShowError(id, message);
    }

    [Server]
    private void HandleGameFinished(Dictionary<int, (string, int)> results)
    {
        PlayerScoreEntryDto[] dtoArray = results.ToDto();
        RpcGameFinished(dtoArray);
    }

    [ClientRpc]
    private void RpcGameFinished(PlayerScoreEntryDto[] results)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        var dict = results.FromDto();
        ui.HandleGameFinished(dict);
    }

    [Server]
    private void HandleGameRestarted()
    {
        RpcGameRestarted();
    }

    [ClientRpc]
    private void RpcGameRestarted()
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.Restart();
    }

    [Server]
    private void HandleGameCleared()
    {
        RpcGameCleared();
    }

    [ClientRpc]
    private void RpcGameCleared()
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.Return();
    }

    [Server]
    private void HandleRemovedPlayer(int playerId)
    {
        RpcRemovedPlayer(playerId);
    }

    [ClientRpc]
    private void RpcRemovedPlayer(int playerId)
    {
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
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
        var ui = UnityEngine.Object.FindObjectOfType<UIProviderNine>();
        if (ui == null)
        {
            return;
        }

        ui.SetDemiSpectator(playerId, isDemiSpectator);
    }

    #endregion
}