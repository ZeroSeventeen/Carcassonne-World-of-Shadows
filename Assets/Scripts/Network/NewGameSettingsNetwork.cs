using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameSettingsNetwork : MonoBehaviour
{
    private CarcassonneNetworkManager Manager =>
        NetworkManager.singleton as CarcassonneNetworkManager;

    [Header("Scenes")]
    public string classicLocalSceneName = "MainGameLocal";
    public string nineLocalSceneName = "MainGameNineLocal";
    public string lobbySceneName = "LobbyScene";


    public void EnterMode(GameMode gameMode, NetworkMode networkMode, string lobbyAddress="", int randomRate=9)
    {
        LobbyGameModeHolder.NextMode = gameMode;
        LobbyGameModeHolder.RandomRate = randomRate;

        switch (networkMode)
        {
            case NetworkMode.Local:
                StartLocal(gameMode);
                break;

            case NetworkMode.CreateLobby:
                StartHostLobby();
                break;

            case NetworkMode.JoinLobby:
            case NetworkMode.Spectator:
                StartClientLobby(lobbyAddress);
                break;
        }
    }

    private void StartLocal(GameMode gameMode)
    {
        switch (gameMode)
        {
            case GameMode.Nine:
                Debug.Log("[SetupGameController] Starting Nine mode (local)");
                SceneManager.LoadScene(nineLocalSceneName);
                break;
            default:
                Debug.Log("[SetupGameController] Starting Nine mode (local)");
                SceneManager.LoadScene(classicLocalSceneName);
                break;
        }
    }

    private void StartHostLobby()
    {
        var mgr = Manager;
        if (mgr == null)
        {
            Debug.LogError("[NewGameSettingsUI] NetworkManager not found");
            return;
        }

        Debug.Log("[SetupGameController] Starting Nine HOST lobby");

        mgr.StartHost();
        SceneManager.LoadScene(lobbySceneName);
    }

    private void StartClientLobby(string lobbyAddress)
    {
        var mgr = Manager;
        if (mgr == null)
        {
            Debug.LogError("[NewGameSettingsUI] NetworkManager not found");
            return;
        }

        Debug.Log("[SetupGameController] Starting Nine CLIENT, address=" + lobbyAddress);

        mgr.networkAddress = lobbyAddress;
        mgr.StartClient();
        SceneManager.LoadScene(lobbySceneName);
    }
}