using System.Collections.Generic;
using GameCore;
using System.Linq;
using Mirror;
using UnityEngine;

public class ClientGameControllerClassic : ClientGameControllerBase
{
    private UIProvider _uiProvider;

    protected override string GameSceneName => "MainGame";

    #region UI binding

    protected override bool FindAndBindUI()
    {
        _uiProvider = Object.FindObjectOfType<UIProvider>();

        if (_uiProvider == null)
            return false;

        _uiProvider.OnRotateCard += OnUIRotateCard;
        _uiProvider.OnTryEmplaceCard += OnUITryEmplaceCard;
        _uiProvider.OnSelectObject += OnUISelectObject;
        _uiProvider.OnTurnFinished += OnUITurnFinished;
        _uiProvider.OnActivateSuitableHighlighting += OnUIActivateSuitableHighlighting;
        _uiProvider.OnShouldRemovePlayer += OnUIShouldRemovePlayer;
        _uiProvider.OnAllLocalPlayersRemoved += OnAllLocalPlayersRemovedBase;
        _uiProvider.OnTrySetDemiSpectator += OnUITrySetDemiSpectator;
        _uiProvider.OnShouldRestart += OnUIShouldRestart;
        _uiProvider.OnShouldReturnToMenu += OnUIShouldReturnToMenu;

        ApplyDeviceIdToUI();
        return true;
    }

    protected override void UnsubscribeUI()
    {
        if (_uiProvider == null)
            return;

        _uiProvider.OnRotateCard -= OnUIRotateCard;
        _uiProvider.OnTryEmplaceCard -= OnUITryEmplaceCard;
        _uiProvider.OnSelectObject -= OnUISelectObject;
        _uiProvider.OnTurnFinished -= OnUITurnFinished;
        _uiProvider.OnActivateSuitableHighlighting -= OnUIActivateSuitableHighlighting;
        _uiProvider.OnShouldRemovePlayer -= OnUIShouldRemovePlayer;
        _uiProvider.OnAllLocalPlayersRemoved -= OnAllLocalPlayersRemovedBase;
        _uiProvider.OnTrySetDemiSpectator -= OnUITrySetDemiSpectator;
        _uiProvider.OnShouldRestart -= OnUIShouldRestart;
        _uiProvider.OnShouldReturnToMenu -= OnUIShouldReturnToMenu;
    }

    protected override void ApplyDeviceIdToUI()
    {
        if (_uiProvider != null)
        {
            _uiProvider.DeviceId = DeviceId;
        }
    }

    #endregion

    #region Host players reporting

    protected override bool ForwardPlayersToServer(PlayerCreationData[] players)
    {
        if (ServerGameControllerClassic.Instance != null)
        {
            ServerGameControllerClassic.Instance.RegisterPlayersFromClient(connectionToClient, players);
            return true;
        }
        return false;
    }

    protected override bool ReportEmptyToServer()
    {
        if (ServerGameControllerClassic.Instance != null)
        {
            ServerGameControllerClassic.Instance.RegisterEmptyDevice(connectionToClient);
            return true;
        }
        return false;
    }

    protected override void ForceGameFinishOnServer()
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.ForceGameFinish();
    }

    protected override void ForceExitAllOnServer()
    {
        if (ServerGameControllerClassic.Instance != null)
        {
            ServerGameControllerClassic.Instance.HandleExitAllToMenuRequest();
            return;
        }
    }

    #endregion

    #region UI handlers -> Commands

    private void OnUIRotateCard()
    {
        CmdRotateCard();
    }

    private void OnUITryEmplaceCard(Position pos)
    {
        CmdTryEmplaceCard(pos);
    }

    private void OnUISelectObject(string id, IEnumerable<Cell> cells)
    {
        var cellArray = cells?.ToArray() ?? System.Array.Empty<Cell>();
        CmdSelectObject(id, cellArray);
    }

    private void OnUITurnFinished()
    {
        CmdFinishTurn();
    }

    private void OnUIActivateSuitableHighlighting()
    {
        CmdActivateSuitableHighlighting();
    }

    private void OnUIShouldRestart()
    {
        CmdRestartGame();
    }

    private void OnUIShouldRemovePlayer(int playerId)
    {
        CmdRemovePlayer(playerId);
    }

    private void OnUITrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        CmdTrySetDemiSpectator(playerId, isDemiSpectator);
    }

    private void OnUIShouldReturnToMenu()
    {
        if (!isLocalPlayer)
        {
            return;
        }

        CmdRequestReturnToMenu();
    }

    [Command]
    private void CmdRequestReturnToMenu()
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.HandleReturnToMenuRequest();
    }

    #endregion

    #region Commands (server)

    [Command]
    private void CmdRotateCard()
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.RotateCard();
    }

    [Command]
    private void CmdTryEmplaceCard(Position pos)
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.TryPlaceTile(pos);
    }

    [Command]
    private void CmdSelectObject(string id, Cell[] cells)
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.SelectObject(id, cells);
    }

    [Command]
    private void CmdFinishTurn()
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.FinishTurn();
    }

    [Command]
    private void CmdActivateSuitableHighlighting()
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.ActivateSuitableHighlighting();
    }

    [Command]
    private void CmdRestartGame()
    {
        if (ServerGameControllerClassic.Instance == null) return;
        ServerGameControllerClassic.Instance.RestartGame();
    }

    [Command]
    private void CmdRemovePlayer(int playerId)
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.RemovePlayer(playerId);
    }

    [Command]
    private void CmdTrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        if (ServerGameControllerClassic.Instance == null)
        {
            return;
        }

        ServerGameControllerClassic.Instance.TrySetDemiSpectator(playerId, isDemiSpectator);
    }

    #endregion
}