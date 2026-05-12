using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class ClientGameControllerBase : NetworkBehaviour
{
    private int _deviceId = -1;

    public int DeviceId
    {
        get => _deviceId;
        set
        {
            _deviceId = value;
            ApplyDeviceIdToUI();
        }
    }

    /// <summary>
    /// Имя игровой сцены для этого контроллера ("MainGame" / "MainGameNine").
    /// </summary>
    protected abstract string GameSceneName { get; }

    #region Unity lifecycle

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "LobbyScene")
        {
            HandleLobbyStart();
            return;
        }

        if (sceneName == GameSceneName)
        {
            HandleGameSceneStart();
        }

        if (!FindAndBindUI())
        {
            return;
        }

        if (DeviceId >= 0)
        {
            ApplyDeviceIdToUI();
        }
    }

    public override void OnStopClient()
    {
        if (isLocalPlayer)
        {
            UnsubscribeUI();
        }

        base.OnStopClient();
    }

    #endregion

    #region Lobby handling

    private void HandleLobbyStart()
    {
        int localCount = LocalPlayerCountHolder.LocalPlayersCount;
        NetworkClient.Send(new ClientPlayerCountMessage { PlayerCount = localCount });

        CmdRequestLobbyPlayerCount();
    }

    private void HandleGameSceneStart()
    {
        SendPlayersConfigToServer();
    }

    [Command]
    private void CmdRequestLobbyPlayerCount()
    {
        var mgr = NetworkManager.singleton as CarcassonneNetworkManager;
        int count = mgr != null ? mgr.LobbyConnections.Count : 0;

        TargetReceiveLobbyPlayerCount(connectionToClient, count);
    }

    [TargetRpc]
    private void TargetReceiveLobbyPlayerCount(NetworkConnection target, int count)
    {
        var lobbyUI = Object.FindObjectOfType<LobbyUI>();
        if (lobbyUI != null)
            lobbyUI.SetConnectedPlayersCount(count);
    }

    #endregion

    #region DeviceId

    [TargetRpc]
    public void TargetSetDeviceId(NetworkConnection target, int deviceId)
    {
        DeviceId = deviceId;

        if (GameCore.PlayersConfigHolder.Players != null)
        {
            for (int i = 0; i < GameCore.PlayersConfigHolder.Players.Count; i++)
            {
                var p = GameCore.PlayersConfigHolder.Players[i];
                p.DeviceId = deviceId;
                GameCore.PlayersConfigHolder.Players[i] = p;
            }
        }

        ApplyDeviceIdToUI();
    }

    protected abstract void ApplyDeviceIdToUI();

    #endregion

    #region Players config sending

    [Client]
    protected void SendPlayersConfigToServer()
    {
        if (isServer && isClient)
        {
            HandleHostPlayersReporting();
            return;
        }

        if (!isLocalPlayer)
        {
            return;
        }

        if (GameCore.PlayersConfigHolder.Players == null || GameCore.PlayersConfigHolder.Players.Count == 0)
        {
            CmdReportNoPlayers();
            return;
        }

        CmdSendPlayersConfig(GameCore.PlayersConfigHolder.Players.ToArray());
    }

    protected void HandleHostPlayersReporting()
    {
        CmdReportNoPlayers();
    }

    [Command]
    private void CmdSendPlayersConfig(GameCore.PlayerCreationData[] players)
    {
        if (!ForwardPlayersToServer(players))
        {
        }
    }

    protected abstract bool ForwardPlayersToServer(GameCore.PlayerCreationData[] players);

    [Command]
    protected void CmdReportNoPlayers()
    {
        if (!ReportEmptyToServer())
        {
        }
    }

    protected abstract bool ReportEmptyToServer();

    #endregion

    #region Disconnect / reasons

    protected void OnAllLocalPlayersRemovedBase()
    {
    }

    [Command]
    protected void CmdRequestDisconnectSelf()
    {
        var conn = connectionToClient;
        if (conn == null)
        {
            return;
        }

        var nm = NetworkManager.singleton as CarcassonneNetworkManager;
        int deviceId = nm != null ? nm.GetDeviceIdForConnection(conn) : -1;

        TargetSetDisconnectReason(connectionToClient, DisconnectReason.DeviceHasNoPlayers);
        conn.Disconnect();
    }

    [TargetRpc]
    protected void TargetSetDisconnectReason(NetworkConnection target, DisconnectReason reason)
    {
        ClientDisconnectState.SetReason(reason);
    }

    [TargetRpc]
    public void TargetNotifyDisconnectReason(NetworkConnection target, DisconnectReason reason)
    {
        ClientDisconnectState.SetReason(reason);

        if (reason == DisconnectReason.TooManyPlayers)
        {
            var nm = NetworkManager.singleton as CarcassonneNetworkManager;
            if (NetworkClient.isConnected && nm != null)
            {
                nm.StopClient();
            }

            SceneManager.LoadScene("SetupGame", LoadSceneMode.Single);
        }
    }

    #endregion

    #region Force game finish (host button)

    public void RequestForceGameFinish()
    {
        if (!isLocalPlayer)
        {
            return;
        }

        CmdForceGameFinish();
    }

    [Command]
    private void CmdForceGameFinish()
    {
        ForceGameFinishOnServer();
    }

    protected abstract void ForceGameFinishOnServer();

    public void RequestExitAllToMenu()
    {
        if (!isLocalPlayer)
        {
            return;
        }

        CmdRequestExitAllToMenu();
    }

    [Command]
    private void CmdRequestExitAllToMenu()
    {
        ForceExitAllOnServer();
    }

    protected abstract void ForceExitAllOnServer();


    #endregion

    #region UI binding

    protected abstract bool FindAndBindUI();

    protected abstract void UnsubscribeUI();

    #endregion
}
