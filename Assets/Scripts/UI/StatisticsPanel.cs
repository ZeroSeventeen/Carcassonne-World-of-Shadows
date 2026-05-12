using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatisticsPanel : MonoBehaviour
{
    public Transform container;
    public GameObject playerInfoPrefab;

    private List<MockPlayer> _players;
    private MockPlayer _currentPlayer;

    private Color _demiSpectatorColor;
    private Color _normalColor;

    private void Awake()
    {
        _demiSpectatorColor = new Color32(0, 170, 179, 255);
        _normalColor = new Color32(0, 0, 0, 255);
    }

    public void ChangeCurrentPlayer(MockPlayer player)
    {
        var previousPlayer = _currentPlayer;
        _currentPlayer = player;
        _players.Add(previousPlayer);
        _players.Remove(player);
    }

    public void Setup(IEnumerable<MockPlayer> players, Action<int> changeHighlightedPlayerCallback)
    {
        _players = players.ToList();

        foreach (var player in players)
        {
            GameObject record = Instantiate(playerInfoPrefab, container);
            record.GetComponent<PlayerInfoEntry>().SetPlayer(player);
            record.GetComponent<PlayerInfoEntry>().OnHighlightArea += changeHighlightedPlayerCallback;
        }
    }

    public void RemovePlayerRecord(MockPlayer player)
    {
        Transform playerEntry = null;

        foreach (Transform child in container)
        {
            var info = child.GetComponent<PlayerInfoEntry>();
            if (info != null && info.IsPlayer(player))
            {
                playerEntry = child;
            }
        }

        if (playerEntry != null)
        {
            _players.Remove(player);
            Destroy(playerEntry.gameObject);
        }
    }

    public void ResetActivePlayer(MockPlayer newActivePlayer)
    {
        if (_players == null)
            return;

        int index = _players.IndexOf(newActivePlayer);
        container.GetChild(index).GetComponent<PlayerInfoEntry>().ResetActivePlayer(true);

        for (int i = 0; i < _players.Count; i++)
        {
            if (i == index)
                continue;
            else
                container.GetChild(i).GetComponent<PlayerInfoEntry>().ResetActivePlayer(false);

        }
    }

    public void ChangeScore(int playerId, int score)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            var player = container.GetChild(i).GetComponent<PlayerInfoEntry>();

            if (player.PlayerId == playerId)
            {
                player.ChangeScore(score);
                break;
            }
        }
    }

    public void ChangeChipsNumber(int playerId, int chipsNumber)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            var player = container.GetChild(i).GetComponent<PlayerInfoEntry>();

            if (player.PlayerId == playerId)
            {
                player.ChangeChipsNumber(chipsNumber);
                break;
            }
        }
    }

    public void SetDemiSpectator(MockPlayer player, bool isDemiSpectator)
    {
        PlayerInfoEntry playerEntry = null;

        foreach (Transform child in container)
        {
            var info = child.GetComponent<PlayerInfoEntry>();
            if (info != null && info.IsPlayer(player))
            {
                playerEntry = info;
            }
        }

        if (playerEntry != null)
        {
            if (isDemiSpectator)
                playerEntry.SetTextColor(_demiSpectatorColor);
            else
                playerEntry.SetTextColor(_normalColor);
        }
    }
}
