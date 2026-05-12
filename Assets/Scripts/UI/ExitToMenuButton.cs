using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitToMenuButton : MonoBehaviour
{
    void Start()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(Exit);
    }

    private void Exit()
    {
        NavigationManager.ToMainMenu();
    }
}
