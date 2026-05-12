using Mirror;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    [Header("UI References")]
    public Text addressText;
    public Text playersCountText;
    public Button startGameButton;
    public Button exitButton;

    private void Start()
    {
        var manager = CarcassonneNetworkManager.Instance;
        if (manager == null)
        {
            return;
        }

        string address;

        if (NetworkServer.active && NetworkClient.isConnected)
        {
            address = GetLocalIPAddress();
        }
        else
        {
            address = manager.networkAddress;
        }

        int port = 7777;

        var transport = Transport.active as TelepathyTransport;
        if (transport != null)
            port = transport.port;

        if (addressText != null)
            addressText.text = $"Ваш ID: {address}";

        if(playersCountText != null)
        {
            int current = manager.LobbyConnections.Count;
            playersCountText.text = $"Подключено устройств: {current}";
        }

        if (startGameButton != null)
        {
            bool isHost = NetworkServer.active && NetworkClient.isConnected;
            startGameButton.onClick.AddListener(OnClickStartGame);
            startGameButton.gameObject.SetActive(isHost);
        }

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
    }

    public void UpdateStartButtonVisibility(bool forceLog = false)
    {
        if (startGameButton == null)
            return;

        bool isServer = NetworkServer.active;
        bool isClientConnected = NetworkClient.isConnected;
        bool isHost = isServer && isClientConnected;

        if (forceLog)
        {
        }

        startGameButton.gameObject.SetActive(isHost);
    }

    public void SetConnectedPlayersCount(int count)
    {
        if (playersCountText != null)
            playersCountText.text = $"{count}";
    }

    private void OnClickStartGame()
    {
        var manager = CarcassonneNetworkManager.Instance;
        if (manager == null) return;

        if (!NetworkServer.active)
        {
            return;
        }

        manager.StartGameFromLobby();
    }

    private void OnExitClicked()
    {
        var manager = CarcassonneNetworkManager.Instance;
        if (manager == null)
        {
            return;
        }

        bool isServer = NetworkServer.active;
        bool isClient = NetworkClient.isConnected;

        if (isServer && isClient)
        {
            LeaveLobbyAsHost();
        }
        else if (isClient)
        {
            LeaveLobbyAsClient();
        }
    }

    private void LeaveLobbyAsClient()
    {
        NetworkManager.singleton.StopClient();
    }

    private void LeaveLobbyAsHost()
    {
        NetworkManager.singleton.StopHost();
    }

    public static string GetLocalIPAddress()
    {
        foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString();
        }
        return "127.0.0.1";
    }
}