using UnityEngine;
using UnityEngine.UI;

public class LogPanel : MonoBehaviour
{
    public Transform container;
    public GameObject logPrefab;
    public ScrollRect scrollRect;

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void AddLog(string log)
    {
        GameObject logEntry = Instantiate(logPrefab, container);
        logEntry.GetComponent<LogEntry>().SetText(log);
        logEntry.transform.SetSiblingIndex(0);
    }

    public void AddLog(string log, Sprite image)
    {
        GameObject logEntry = Instantiate(logPrefab, container);
        logEntry.GetComponent<LogEntry>().SetText(log);
        logEntry.GetComponent<LogEntry>().SetImage(image);
        logEntry.transform.SetSiblingIndex(0);
    }

    public void HandleRestart()
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }

    public void ChangeActive()
    {
        gameObject.SetActive(!gameObject.activeSelf);
        scrollRect.verticalNormalizedPosition = 1f;
    }
}
