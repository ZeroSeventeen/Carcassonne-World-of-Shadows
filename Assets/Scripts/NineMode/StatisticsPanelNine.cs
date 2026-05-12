using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatisticsPanelNine : MonoBehaviour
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

    public void Setup(IEnumerable<MockPlayer> players)
    {
        ClearContainer(container);
        _players = players.ToList();

        foreach (var player in players)
        {
            GameObject record = Instantiate(playerInfoPrefab, container);
            record.GetComponent<PlayerInfoEntryNine>().SetPlayer(player);
            record.GetComponent<PlayerInfoEntryNine>().SetStatus(NineStatus.InProcess);
        }
    }

    public void RemovePlayerRecord(MockPlayer player)
    {
        Transform playerEntry = null;

        foreach (Transform child in container)
        {
            var info = child.GetComponent<PlayerInfoEntryNine>();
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
        container.GetChild(index).GetComponent<PlayerInfoEntryNine>().ResetActivePlayer(true);

        for (int i = 0; i < _players.Count; i++)
        {
            if (i == index)
                continue;
            else
                container.GetChild(i).GetComponent<PlayerInfoEntryNine>().ResetActivePlayer(false);

        }
    }

    public void ChangeScore(int playerId, int score)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            var player = container.GetChild(i).GetComponent<PlayerInfoEntryNine>();

            if (player.PlayerId == playerId)
            {
                player.ChangeScore(score);
                break;
            }
        }
    }

    public void ChangeStatus(int playerId, NineStatus status)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            var player = container.GetChild(i).GetComponent<PlayerInfoEntryNine>();

            if (player.PlayerId == playerId)
            {
                player.SetStatus(status);
                break;
            }
        }
    }

    public void SetDemiSpectator(MockPlayer player, bool isDemiSpectator)
    {
        PlayerInfoEntryNine playerEntry = null;

        foreach (Transform child in container)
        {
            var info = child.GetComponent<PlayerInfoEntryNine>();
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

    public void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Transform child = container.GetChild(i);
            Destroy(child.gameObject);
        }
    }
}
