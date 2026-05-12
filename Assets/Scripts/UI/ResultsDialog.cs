using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ResultsDialog : MonoBehaviour
{
    public GameObject dialogPanel;
    public Transform listContainer;
    public GameObject playerResultPrefab;
    public GameObject playerResultHeaderPrefab;
    public Button restartButton;
    public Button returnButton;

    public event Action OnShouldRestart;
    public event Action OnShouldReturn;

    private void Awake()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(HandleRestartClick);

        if (returnButton != null)
            returnButton.onClick.AddListener(HandleReturnClick);
    }

    public void OpenDialog(Dictionary<int, (string, int)> results)
    {
        var orderedResult = results.OrderByDescending(pair => pair.Value.Item2);

        if (dialogPanel == null || playerResultPrefab == null || listContainer == null)
        {
            return;
        }

        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }

        Instantiate(playerResultHeaderPrefab, listContainer);
        bool isFirst = true;

        foreach (var kvpair in orderedResult)
        {
            GameObject record = Instantiate(playerResultPrefab, listContainer);
            record.GetComponent<PlayerResultEntry>().SetInfo(kvpair.Value.Item1, kvpair.Value.Item2.ToString());

            if (isFirst)
            {
                record.GetComponent<PlayerResultEntry>().SetWinner();
                isFirst = false;
            }
        }

        dialogPanel.SetActive(true);
    }

    private void HandleRestartClick()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        OnShouldRestart?.Invoke();
    }

    private void HandleReturnClick()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        OnShouldReturn?.Invoke();
    }

    public void Hide()
    {
        dialogPanel.SetActive(false);
    }
}
