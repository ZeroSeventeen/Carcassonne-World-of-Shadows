using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalPlayerManager : MonoBehaviour
{
    private int _deviceId;
    private bool _allFinished = false;
    private List<MockPlayer> _players;
    private Dictionary<int, bool> _playersFinished;
    private MockPlayer _currentPlayer;

    public int CurrentPlayerId => _currentPlayer.Id;
    public bool AllFinished => _allFinished;

    public event Action<int> OnCurrentPlayerChanged;
    public event Action OnAllFinished;

    public int DeviceId => _deviceId;

    public IReadOnlyList<MockPlayer> Players
    {
        get => _players;
    }

    public void SetupPlayers(List<GameCore.PlayerCreationData> players)
    {
        _players = new List<MockPlayer>();
        _playersFinished = new Dictionary<int, bool>();

        for (int i = 0; i < players.Count; i++)
        {
            var player = new MockPlayer(players[i].Id, players[i].DeviceId, players[i].Name, players[i].Color);
            _players.Add(player);

            if (players[i].DeviceId == _deviceId)
                _playersFinished.Add(players[i].Id, false);
        }

        var localPlayers = GetPlayersByDeviceId(_deviceId);

        if (localPlayers.Count > 0)
            _currentPlayer = localPlayers[0];
    }

    public MockPlayer GetPlayer(int id)
    {
        foreach (var player in _players)
        {
            if (player.Id == id)
                return player;
        }

        return null;
    }

    public void RemovePlayer(int id)
    {
        var player = GetPlayer(id);

        if (player == null)
            return;

        _playersFinished.Remove(id);
        _players.Remove(player);

        if (_currentPlayer == player)
            _currentPlayer = null;

        if (_currentPlayer == null)
            MakeMoveTransition();
    }

    public List<MockPlayer> GetPlayersByDeviceId(int deviceId)
    {
        var players = new List<MockPlayer>();

        foreach (var p in _players)
        {
            if (p.DeviceId == deviceId)
                players.Add(p);
        }

        return players;
    }

    public void SetDeviceId(int devId)
    {
        _deviceId = devId;
    }

    public void MakeMoveTransition()
    {
        if (_allFinished)
        {
            OnAllFinished?.Invoke();
            return;
        }

        var localPlayers = GetPlayersByDeviceId(_deviceId);
        bool foundUnfinished = false;

        foreach (var p in localPlayers)
        {
            if (!_playersFinished[p.Id])
            {
                _currentPlayer = p;
                foundUnfinished = true;
                OnCurrentPlayerChanged?.Invoke(p.Id);
                break;
            }
        }

        if (!foundUnfinished)
        {
            _allFinished = true;
            OnAllFinished?.Invoke();
        }
    }

    public void SetPlayerFinished(int id)
    {
        if (_playersFinished.ContainsKey(id))
            _playersFinished[id] = true;
    }

    public void Restart()
    {
        _playersFinished = new Dictionary<int, bool>();
        _allFinished = false;

        foreach (var p in _players)
            _playersFinished.Add(p.Id, false);

        var localPlayers = GetPlayersByDeviceId(_deviceId);

        if (localPlayers.Count > 0)
            _currentPlayer = localPlayers[0];

        if (_currentPlayer != null)
            OnCurrentPlayerChanged?.Invoke(_currentPlayer.Id);
    }
}