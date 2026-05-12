using GameCore;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerRowUI : MonoBehaviour
{
    [Header("UI References")]
    public Text playerLabel;
    public TMP_InputField nameInput;
    public Image chipImage;
    public Button removeButton;

    [HideInInspector] public int index;
    [HideInInspector] public ChipColor chipColor;

    public void SetIndex(int i)
    {
        index = i;
        if (playerLabel != null)
            playerLabel.text = $"Игрок {index}";
    }

    public string GetPlayerName()
    {
        var text = nameInput != null ? nameInput.text : "";
        if (string.IsNullOrWhiteSpace(text))
            return $"Игрок {index}";
        return text.Trim();
    }
}
