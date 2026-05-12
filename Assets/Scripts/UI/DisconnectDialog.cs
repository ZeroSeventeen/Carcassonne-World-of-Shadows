using UnityEngine;
using UnityEngine.UI;

public class DisconnectDialog : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text messageText;
    [SerializeField] private Button okButton;

    private void Awake()
    {
        if (panelRoot == null)
            panelRoot = gameObject;

        if (okButton != null)
            okButton.onClick.AddListener(Hide);
    }

    private void OnDestroy()
    {
        if (okButton != null)
            okButton.onClick.RemoveListener(Hide);
    }

    public void ShowIfNeeded()
    {
        var reason = ClientDisconnectState.LastReason;
        if (reason == DisconnectReason.None || reason == DisconnectReason.ExitToMenu)
        {
            panelRoot.SetActive(false);
            return;
        }

        string message;
        switch (reason)
        {
            case DisconnectReason.TooManyPlayers:
                message = "Подключение отклонено: суммарное количество игроков превышает допустимый лимит (5).";
                break;
            case DisconnectReason.NetworkError:
                message = "Подключение прервано: ошибка сети или сервер недоступен.";
                break;
            case DisconnectReason.KickedByServer:
                message = "Вы были отключены от сервера.";
                break;
            default:
                message = "Подключение прервано.";
                break;
        }

        Show(message);
        ClientDisconnectState.Reset();
    }

    public void Show(string message)
    {
        if (messageText != null)
            messageText.text = message;

        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    public void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
}
