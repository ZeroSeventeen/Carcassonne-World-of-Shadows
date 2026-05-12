using Mirror;
using UnityEngine;

public class NetworkShutdownOnMenu : MonoBehaviour
{
    private bool _shutdownDone = false;

    private void Start()
    {
        TryShutdownIfNeeded();
        ClientDisconnectState.SetReason(DisconnectReason.None);
    }

    private void TryShutdownIfNeeded()
    {
        if (_shutdownDone)
            return;

        var nm = NetworkManager.singleton as CarcassonneNetworkManager;
        if (nm == null)
        {
            Debug.LogWarning("[NetworkShutdownOnMenu] No NetworkManager found, nothing to shutdown");
            _shutdownDone = true;
            return;
        }

        bool isServer = NetworkServer.active;
        bool isClient = NetworkClient.isConnected;

        if (!isServer && !isClient)
        {
            Debug.Log("[NetworkShutdownOnMenu] No active network, nothing to shutdown");
            _shutdownDone = true;
            return;
        }

        Debug.Log($"[NetworkShutdownOnMenu] Shutting down network. isServer={isServer}, isClient={isClient}");

        if (isServer && isClient)
        {
            nm.StopHost();
        }
        else if (isClient)
        {
            nm.StopClient();
        }
        else if (isServer)
        {
            nm.StopServer();
        }

        _shutdownDone = true;
    }
}
