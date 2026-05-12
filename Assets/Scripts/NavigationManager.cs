using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class NavigationManager
{
    public const string menu = "MainMenu";
    public const string classic = "MainGame";
    public const string setup = "SetupGame";

    public static void ToMainMenu()
    {
        SceneManager.LoadScene(menu);
    }

    public static void ToSetup()
    {
        SceneManager.LoadScene(setup, LoadSceneMode.Single);
    }

    public static void StartClassic()
    {
        SceneManager.LoadScene(classic);
    }
}
