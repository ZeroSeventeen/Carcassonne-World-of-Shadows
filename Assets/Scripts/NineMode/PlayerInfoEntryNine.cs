using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoEntryNine : MonoBehaviour
{
    public Text Name;
    public Text Score;
    public Image StatusImage;

    private MockPlayer _player;
    private NineStatus _status;

    public int PlayerId
    {
        get => _player.Id;
    }

    public void SetStatus(NineStatus status)
    {
        _status = status;
        StatusImage.sprite = AssetsManager.GetNineStatus(status);
    }

    public void SetPlayer(MockPlayer player)
    {
        _player = player;
        Name.text = player.Name;
        Score.text = "0";
    }

    public void ChangeScore(int newScore)
    {
        Score.text = newScore.ToString();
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
    }
}
