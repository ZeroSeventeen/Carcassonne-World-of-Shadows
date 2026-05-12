using System.Linq;
using Mirror;
using UnityEngine;

public static class ExitHandler
{
    public static void Exit()
    {
        bool isServer = NetworkServer.active;
        bool isClient = NetworkClient.isConnected;

        if (isServer && isClient)
        {
            RequestForceGameFinishAsHost();
        }
        else if (isClient)
        {
            ExitToMainMenuClient();
        }
        else
        {
            ToMainMenuLocal();
        }
    }

    public static void ToMenu()
    {
        bool isServer = NetworkServer.active;
        bool isClient = NetworkClient.isConnected;

        if (isServer && isClient)
        {
            RequestExitAllToMenuFromHost();
            return;
        }

        if (isClient)
        {
            ExitToMainMenuClient();
            return;
        }

        ToMainMenuLocal();
    }

    private static void RequestExitAllToMenuFromHost()
    {
        var ccClassic = Object.FindObjectsOfType<ClientGameControllerClassic>()
                              .FirstOrDefault(c => c.isLocalPlayer);
        if (ccClassic != null)
        {
            ccClassic.RequestExitAllToMenu();
            return;
        }

        var ccNine = Object.FindObjectsOfType<ClientGameControllerNine>()
                           .FirstOrDefault(c => c.isLocalPlayer);
        if (ccNine != null)
        {
            ccNine.RequestExitAllToMenu();
            return;
        }

        ToMainMenuLocal();
    }

    private static void ExitToMainMenuClient()
    {
        ClientDisconnectState.SetReason(DisconnectReason.ExitToMenu);

        var nm = NetworkManager.singleton as CarcassonneNetworkManager;

        if (NetworkClient.isConnected && nm != null)
        {
            nm.StopClient();
        }

        ToMainMenuLocal();
    }

    private static void ToMainMenuLocal()
    {
        ClientDisconnectState.Reset();
        NavigationManager.ToMainMenu();
    }

    private static void RequestForceGameFinishAsHost()
    {
        var ccClassic = Object.FindObjectsOfType<ClientGameControllerClassic>()
                              .FirstOrDefault(c => c.isLocalPlayer);
        if (ccClassic != null)
        {
            ccClassic.RequestForceGameFinish();
            return;
        }

        var ccNine = Object.FindObjectsOfType<ClientGameControllerNine>()
                           .FirstOrDefault(c => c.isLocalPlayer);
        if (ccNine != null)
        {
            ccNine.RequestForceGameFinish();
            return;
        }
    }
}
