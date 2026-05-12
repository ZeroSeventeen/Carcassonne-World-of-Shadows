using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ErrorDialog : MonoBehaviour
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
