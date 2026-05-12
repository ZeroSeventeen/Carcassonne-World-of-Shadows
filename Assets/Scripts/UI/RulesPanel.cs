using UnityEngine;
using UnityEngine.UI;

public class RulesPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button okButton;
    [SerializeField] private Button showButton;

    private void Awake()
    {
        if (panelRoot == null)
            panelRoot = gameObject;

        if (okButton != null)
            okButton.onClick.AddListener(Hide);

        if (showButton != null)
            showButton.onClick.AddListener(Show);
    }

    private void OnDestroy()
    {
        if (okButton != null)
            okButton.onClick.RemoveListener(Hide);
    }

    public void Show()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    public void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
}
