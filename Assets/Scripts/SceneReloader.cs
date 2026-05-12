using UnityEngine.SceneManagement;

public static class SceneReloader
{
    public static string SetupGameSceneName = "SetupGame";

    public static void LoadSetupGame()
    {
        SceneManager.LoadScene(SetupGameSceneName, LoadSceneMode.Single);
    }
}
