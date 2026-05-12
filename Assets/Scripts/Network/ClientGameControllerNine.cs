using System.Collections.Generic;
using GameCore;
using Mirror;
using UnityEngine;

public class ClientGameControllerNine : ClientGameControllerBase
{
    private UIProviderNine _uiProvider;

    protected override string GameSceneName => "MainGameNine";

    #region UI binding

    protected override bool FindAndBindUI()
    {
        _uiProvider = Object.FindObjectOfType<UIProviderNine>();

        if (_uiProvider == null)
            return false;

        _uiProvider.OnCheckLayout += OnUICheckLayout;
        _uiProvider.OnShouldRestart += OnUIShouldRestart;
        _uiProvider.OnShouldReturnToMenu += OnUIShouldReturnToMenu;
        _uiProvider.OnShouldRemovePlayer += OnUIShouldRemovePlayer;
        _uiProvider.OnAllLocalPlayersRemoved += OnAllLocalPlayersRemoved;
        _uiProvider.OnTrySetDemiSpectator += OnUITrySetDemiSpectator;

        ApplyDeviceIdToUI();
        return true;
    }

    protected override void UnsubscribeUI()
    {
        if (_uiProvider == null)
            return;

        _uiProvider.OnCheckLayout -= OnUICheckLayout;
        _uiProvider.OnShouldRestart -= OnUIShouldRestart;
        _uiProvider.OnShouldReturnToMenu -= OnUIShouldReturnToMenu;
        _uiProvider.OnShouldRemovePlayer -= OnUIShouldRemovePlayer;
        _uiProvider.OnAllLocalPlayersRemoved -= OnAllLocalPlayersRemoved;
        _uiProvider.OnTrySetDemiSpectator -= OnUITrySetDemiSpectator;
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
        if (ServerGameControllerNine.Instance != null)
        {
            ServerGameControllerNine.Instance.RegisterPlayersFromClient(connectionToClient, players);
            return true;
        }
        return false;
    }

    protected override bool ReportEmptyToServer()
    {
        if (ServerGameControllerNine.Instance != null)
        {
            ServerGameControllerNine.Instance.RegisterEmptyDevice(connectionToClient);
            return true;
        }
        return false;
    }

    protected override void ForceGameFinishOnServer()
    {
        if (ServerGameControllerNine.Instance == null)
        {
            return;
        }

        ServerGameControllerNine.Instance.ForceGameFinish();
    }

    protected override void ForceExitAllOnServer()
    {
        if (ServerGameControllerNine.Instance != null)
        {
            ServerGameControllerNine.Instance.HandleExitAllToMenuRequest();
            return;
        }
    }

    #endregion

    #region UI handlers -> Commands

    private void OnUICheckLayout(Dictionary<GameCore.Position, (int, int)> fieldConfig, int playerId)
    {
        var layoutDtos = NetworkDtoConverter.ToDto(fieldConfig);
        CmdCheckLayout(layoutDtos, playerId);
    }

    private void OnUIShouldRestart()
    {
        CmdRestartGame();
    }

    private void OnUIShouldReturnToMenu()
    {
        if (!isServer)
        {
            CmdRequestDisconnectSelf();
            return;
        }
    }

    private void OnUIShouldRemovePlayer(int playerId)
    {
        CmdRemovePlayer(playerId);
    }

    private void OnAllLocalPlayersRemoved()
    {
        OnAllLocalPlayersRemovedBase();
        TriggerExitLogicAfterAllPlayersRemoved();
    }

    private void TriggerExitLogicAfterAllPlayersRemoved()
    {
        bool isServer = NetworkServer.active;
        bool isClient = NetworkClient.isConnected;

        if (!isClient)
        {
            NavigationManager.ToMainMenu();
            return;
        }

        if (isServer && isClient)
        {
            RequestForceGameFinish();
        }
        else
        {
            ExitHandler.Exit();
        }
    }

    private void OnUITrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        CmdTrySetDemiSpectator(playerId, isDemiSpectator);
    }

    #endregion

    #region Commands (server)

    [Command]
    private void CmdCheckLayout(NineCardLayoutDto[] layoutDtos, int playerId)
    {
        if (ServerGameControllerNine.Instance == null)
        {
            return;
        }

        var fieldConfig = NetworkDtoConverter.FromDto(layoutDtos);
        ServerGameControllerNine.Instance.CheckReport(fieldConfig, playerId);
    }

    [Command]
    private void CmdRestartGame()
    {
        if (ServerGameControllerNine.Instance == null)
        {
            return;
        }

        ServerGameControllerNine.Instance.RestartGame();
    }

    [Command]
    private void CmdRemovePlayer(int playerId)
    {
        if (ServerGameControllerNine.Instance == null)
        {
            return;
        }

        ServerGameControllerNine.Instance.RemovePlayer(playerId);
    }

    [Command]
    private void CmdTrySetDemiSpectator(int playerId, bool isDemiSpectator)
    {
        if (ServerGameControllerNine.Instance == null)
        {
            return;
        }

        ServerGameControllerNine.Instance.TrySetDemiSpectator(playerId, isDemiSpectator);
    }

    #endregion
}