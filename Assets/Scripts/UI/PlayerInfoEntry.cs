using GameCore;
using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoEntry : MonoBehaviour
{
    public Text Name;
    public Text Score;
    public Text ChipsNumber;
    public Button InfoButton;
    public Button HLButton;
    public ChipsPanel ChipsPanel;

    public event Action<int> OnHighlightArea;

    private MockPlayer _player;
    private bool _isInfoOn = false;

    public int PlayerId
    {
        get => _player.Id;
    }

    void Start()
    {
        ChipsPanel.gameObject.SetActive(false);
        InfoButton.onClick.AddListener(HandleInfoButtonClick);
        HLButton.onClick.AddListener(HandleHLButtonClick);
    }

    public void SetPlayer(MockPlayer player)
    {
        _player = player;
        Name.text = player.Name;
        Score.text = "0";

        InfoButton.GetComponent<Image>().sprite = AssetsManager.GetChip(_player.Color, false);
        HLButton.GetComponent<Image>().sprite = AssetsManager.GetHighlighter(GameUtils.ChipColorToHighlighterColor(_player.Color), HighlighterClass.Striped);

        ChipsPanel.ResetImages(player);
    }

    public void ChangeScore(int newScore)
    {
        Score.text = newScore.ToString();
    }

    public void ChangeChipsNumber(int chipsNumber)
    {
        ChipsNumber.text = chipsNumber.ToString();
    }

    public void HandleInfoButtonClick()
    {
        _isInfoOn = !_isInfoOn;
        ChipsPanel.gameObject.SetActive(_isInfoOn);
    }

    public void HandleHLButtonClick()
    {
        OnHighlightArea?.Invoke(_player.Id);
    }

    public void ResetActivePlayer(bool isActivePlayer)
    {
        if (isActivePlayer)
            Name.fontStyle = FontStyle.BoldAndItalic;
        else
            Name.fontStyle = FontStyle.Normal;
    }

    internal bool IsPlayer(MockPlayer player)
    {
        return (_player.Name == player.Name && _player.Color == player.Color);
    }

    internal void SetTextColor(Color color)
    {
        Name.color = color;
        Score.color = color;
        ChipsNumber.color = color;
    }
}
