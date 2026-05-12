using Mirror;
using UnityEngine;

public class LobbyClientNotifier : NetworkBehaviour
{
    public static LobbyClientNotifier ServerInstance { get; private set; }

    public override void OnStartServer()
    {
        base.OnStartServer();

        if (ServerInstance == null)
        {
            ServerInstance = this;
            Debug.Log("[LobbyClientNotifier] ServerInstance assigned, netId=" + netId);
        }
    }

    public override void OnStopServer()
    {
        if (ServerInstance == this)
            ServerInstance = null;

        base.OnStopServer();
    }

    [ClientRpc]
    public void RpcLobbyPlayerCountChanged(int count)
    {
        Debug.Log($"[LobbyClientNotifier] RpcLobbyPlayerCountChanged {count} on " +
                  (isServer ? "SERVER" : "CLIENT"));

        var lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI != null)
        {
            lobbyUI.SetConnectedPlayersCount(count);
        }
        else
        {
            Debug.LogWarning("[LobbyClientNotifier] RpcLobbyPlayerCountChanged: LobbyUI not found on client");
        }
    }
}
