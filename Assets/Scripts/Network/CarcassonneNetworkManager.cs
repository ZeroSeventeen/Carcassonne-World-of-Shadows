using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CarcassonneNetworkManager : NetworkManager
{
    const int maxTotalPlayers = 5;

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenu";
    public string setupGameSceneName = "SetupGame";

    private readonly Dictionary<int, int> _playersPerConnection = new Dictionary<int, int>();
    private int _hostPlayersCount = 0;

    public static int CurrentLobbyDeviceCount { get; private set; } = 0;

    public static DisconnectReason LocalDisconnectReason { get; set; } = DisconnectReason.None;

    public bool IsExitInProcess { get; set; } = false;

    public static CarcassonneNetworkManager Instance { get; private set; }

    [Header("Scenes")]
    public string classicLocalScene = "MainGameLocal";
    public string classicNetScene = "MainGame";
    public string nineLocalScene = "MainGameNineLocal";
    public string nineNetScene = "MainGameNine";
    public string mainMenuScene = "MainMenu";
    public string setupGameScene = "SetupGame";

    [Header("Prefabs")]
    public GameObject serverGameControllerPrefab;
    public GameObject serverGameControllerNinePrefab;
    public GameObject lobbyNetworkProxyPrefab;
    public GameObject classicPlayerPrefab;
    public GameObject ninePlayerPrefab;

    private GameObject _serverGameControllerInstance;

    public readonly List<NetworkConnectionToClient> LobbyConnections = new List<NetworkConnectionToClient>();

    private readonly Dictionary<int, int> _connectionIdToDeviceId = new Dictionary<int, int>();
    private int _nextDeviceId = 0;

    // Флаг: игра уже началась, новых игроков не пускаем
    public bool GameStarted { get; private set; } = false;

    public override void Awake()
    {
        base.Awake();

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        IsExitInProcess = false;

        GameStarted = false;
        LobbyConnections.Clear();
        _connectionIdToDeviceId.Clear();
        _nextDeviceId = 0;

        _hostPlayersCount = GameCore.PlayersConfigHolder.Players?.Count ?? 0;

        NetworkServer.RegisterHandler<ClientPlayersConfigMessage>(OnClientPlayersConfigMessageReceived);
        NetworkServer.RegisterHandler<ClientPlayerCountMessage>(OnClientPlayerCountMessage);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        LocalDisconnectReason = DisconnectReason.None;
        ClientDisconnectState.Reset();
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        base.OnServerSceneChanged(sceneName);

        if (sceneName == nineNetScene)
        {
            if (serverGameControllerNinePrefab != null)
            {
                var inst = Instantiate(serverGameControllerNinePrefab);
                NetworkServer.Spawn(inst);
            }
        }

        if (sceneName == onlineScene)
        {
            if (lobbyNetworkProxyPrefab != null)
            {
                var proxyInstance = Instantiate(lobbyNetworkProxyPrefab);
                NetworkServer.Spawn(proxyInstance);
            }
        }

        if (sceneName == classicNetScene)
        {
            if (serverGameControllerPrefab != null)
            {
                _serverGameControllerInstance = Instantiate(serverGameControllerPrefab);
                NetworkServer.Spawn(_serverGameControllerInstance);
            }
        }
    }

    public override void OnStopServer()
    {
        if (_serverGameControllerInstance != null)
        {
            NetworkServer.Destroy(_serverGameControllerInstance);
            _serverGameControllerInstance = null;
        }

        base.OnStopServer();

        GameStarted = false;
        GameStarted = false;
        LobbyConnections.Clear();
        _connectionIdToDeviceId.Clear();
        _playersPerConnection.Clear();
        _nextDeviceId = 0;
    }

    public override void OnServerConnect(NetworkConnectionToClient conn)
    {
        base.OnServerConnect(conn);

        if (GameStarted)
        {
            conn.Disconnect();
            return;
        }

        LobbyConnections.Add(conn);

        int deviceId = _nextDeviceId++;
        _connectionIdToDeviceId[conn.connectionId] = deviceId;

        NotifyLobbyPlayerCountChanged();
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        base.OnServerAddPlayer(conn);

        if (_connectionIdToDeviceId.TryGetValue(conn.connectionId, out int deviceId))
        {
            SendDeviceIdToClient(conn, deviceId);
        }
    }

    [Server]
    private void SendDeviceIdToClient(NetworkConnectionToClient conn, int deviceId)
    {
        if (conn.identity == null)
        {
            return;
        }

        var clientControllerClassic = conn.identity.GetComponent<ClientGameControllerClassic>();
        if (clientControllerClassic != null)
        {
            clientControllerClassic.TargetSetDeviceId(conn, deviceId);
            return;
        }

        var clientControllerNine = conn.identity.GetComponent<ClientGameControllerNine>();
        if (clientControllerNine != null)
        {
            clientControllerNine.TargetSetDeviceId(conn, deviceId);
            return;
        }
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        if (IsExitInProcess)
        {
            base.OnServerDisconnect(conn);
            return;
        }

        int deviceId = GetDeviceIdForConnection(conn);

        LobbyConnections.Remove(conn);
        _connectionIdToDeviceId.Remove(conn.connectionId);

        if (ServerGameControllerClassic.Instance != null && deviceId >= 0)
        {
            ServerGameControllerClassic.Instance.RemoveAllPlayersOfDevice(deviceId);
        }

        if (ServerGameControllerNine.Instance != null && deviceId >= 0)
        {
            ServerGameControllerNine.Instance.HandleDeviceDisconnect(deviceId);
        }

        NotifyLobbyPlayerCountChanged();

        base.OnServerDisconnect(conn);
    }

    [Server]
    private void NotifyLobbyPlayerCountChanged()
    {
        int count = LobbyConnections.Count;
        CurrentLobbyDeviceCount = count;

        var notifier = LobbyClientNotifier.ServerInstance;
        if (notifier != null)
        {
            notifier.RpcLobbyPlayerCountChanged(count);
        }
    }

    [Server]
    public void StartGameFromLobby()
    {
        if (GameStarted) return;

        if (LobbyGameModeHolder.NextMode == GameMode.Nine)
        {
            StartGameFromLobbyNine();
        }
        else
        {
            StartGameFromLobbyClassic();
        }
    }

    [Server]
    public void StartGameFromLobbyClassic()
    {
        if (GameStarted) return;

        GameStarted = true;
        maxConnections = LobbyConnections.Count;

        playerPrefab = classicPlayerPrefab;
        ServerChangeScene(classicNetScene);
    }

    [Server]
    public void StartGameFromLobbyNine()
    {
        if (GameStarted) return;

        GameStarted = true;
        maxConnections = LobbyConnections.Count;

        playerPrefab = ninePlayerPrefab;
        ServerChangeScene(nineNetScene);
    }

    [Server]
    public int GetDeviceIdForConnection(NetworkConnectionToClient conn)
    {
        if (_connectionIdToDeviceId.TryGetValue(conn.connectionId, out int id))
            return id;
        return -1;
    }

    [Server]
    private void OnClientPlayersConfigMessageReceived(NetworkConnectionToClient conn, ClientPlayersConfigMessage msg)
    {
        int deviceIdServer = GetDeviceIdForConnection(conn);

        if (deviceIdServer < 0)
        {
            return;
        }

        if (msg.Players == null || msg.Players.Length == 0)
        {
            return;
        }

        var occupiedColors = new HashSet<GameCore.ChipColor>(
            GameCore.PlayersConfigHolder.Players.Select(p => p.Color)
        );

        GameCore.ChipColor[] allColors = {
            GameCore.ChipColor.Blue,
            GameCore.ChipColor.Green,
            GameCore.ChipColor.Cyan,
            GameCore.ChipColor.Purple,
            GameCore.ChipColor.Yellow
        };

        var rnd = new System.Random();
        var freeColors = allColors.Where(c => !occupiedColors.Contains(c)).ToList();

        foreach (var dto in msg.Players)
        {
            var data = dto.ToData();
            data.DeviceId = deviceIdServer;

            GameCore.ChipColor chosenColor;
            if (freeColors.Count > 0)
            {
                int idx = rnd.Next(freeColors.Count);
                chosenColor = freeColors[idx];
                freeColors.RemoveAt(idx);
                occupiedColors.Add(chosenColor);
            }
            else
            {
                chosenColor = data.Color;
            }

            data.Color = chosenColor;

            GameCore.PlayersConfigHolder.Players.Add(data);
        }
    }

    [Server]
    private void OnClientPlayerCountMessage(NetworkConnectionToClient conn, ClientPlayerCountMessage msg)
    {
        if (conn.connectionId == 0)
        {
            return;
        }

        _playersPerConnection[conn.connectionId] = msg.PlayerCount;

        int existingClientsPlayers = 0;
        foreach (var kvp in _playersPerConnection)
        {
            if (kvp.Key == conn.connectionId)
                continue;
            existingClientsPlayers += kvp.Value;
        }

        int newDevicePlayers = msg.PlayerCount;
        int totalIfAccept = _hostPlayersCount + existingClientsPlayers + newDevicePlayers;

        if (totalIfAccept > maxTotalPlayers)
        {
            var clientControllerClassic = conn.identity.GetComponent<ClientGameControllerClassic>();
            if (clientControllerClassic != null)
            {
                clientControllerClassic.TargetNotifyDisconnectReason(conn, DisconnectReason.TooManyPlayers);
            }

            var clientControllerNine = conn.identity.GetComponent<ClientGameControllerNine>();
            if (clientControllerNine != null)
            {
                clientControllerNine.TargetNotifyDisconnectReason(conn, DisconnectReason.TooManyPlayers);
            }

            _playersPerConnection.Remove(conn.connectionId);
            return;
        }
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();

        if (ClientDisconnectState.LastReason == DisconnectReason.None)
        {
            ClientDisconnectState.SetReason(DisconnectReason.NetworkError);
        }

        var reason = ClientDisconnectState.LastReason;

        switch (reason)
        {
            case DisconnectReason.ExitToMenu:
                break;

            case DisconnectReason.DeviceHasNoPlayers:
                SceneManager.LoadScene(mainMenuScene, LoadSceneMode.Single);
                break;

            case DisconnectReason.TooManyPlayers:
                SceneManager.LoadScene(setupGameScene, LoadSceneMode.Single);
                break;

            case DisconnectReason.NetworkError:
            default:
                SceneManager.LoadScene(setupGameScene, LoadSceneMode.Single);
                break;
        }
    }
}
