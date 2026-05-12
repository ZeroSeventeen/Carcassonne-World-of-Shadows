using System;
using System.Collections;
using System.Collections.Generic;
using GameCore;
using UnityEngine;

public class ChipObjectsManager : MonoBehaviour
{
    private List<MockPlayer> _players;

    public event Action<string> OnCheckCanReturnChip;

    public IReadOnlyList<MockPlayer> Players
    {
        get => _players;
    }

    public void SetupPlayers(List<PlayerCreationData> players)
    {
        _players = new List<MockPlayer>();

        for (int i = 0; i < players.Count; i++)
        {
            var player = new MockPlayer(players[i].Id, players[i].DeviceId, players[i].Name, players[i].Color);
            _players.Add(player);
        }

        foreach (var player in _players)
        {
            player.OnCheckCanReturnChip += CheckCanReturnChip;
        }
    }

    public void CheckCanReturnChip(string id)
    {
        OnCheckCanReturnChip?.Invoke(id);
    }

    public void EmplaceChip(int playerId, int chipId, Vector3 position, bool field)
    {
        GetPlayer(playerId).EmplaceChip(chipId, position, field);
    }

    public void ReturnChip(int playerId, int chipId)
    {
        var player = GetPlayer(playerId);

        if (player == null)
            return;

        GetPlayer(playerId).ReturnChip(chipId);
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

        player.ReturnAllChips();
        _players.Remove(player);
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
}

public class MockPlayer
{
    private const int MaxChips = 8;

    private int _id;
    private int _deviceId;
    private string _name;
    private ChipColor _color;
    private MockChip[] _chips = new MockChip[MaxChips];

    public event Action<string> OnCheckCanReturnChip;

    public int Id
    {
        get => _id;
    }

    public int DeviceId
    {
        get => _deviceId;
    }
    
    public string Name
    {
        get => _name;
    }

    public ChipColor Color
    {
        get => _color;
    }

    public int ChipsNumber => _chips.Length;

    public IReadOnlyList<MockChip> Chips => _chips;

    public MockPlayer(int id, int deviceId, string name, ChipColor color)
    {
        _id = id;
        _deviceId = deviceId;
        _color = color;
        _name = name;

        InitializeChips();
    }

    public void InitializeChips()
    {
        for (int i = 0; i < _chips.Length; i++)
        {
            _chips[i] = new MockChip(i, _color);
            _chips[i].OnCheckCanReturn += CheckCanReturnChip;
        }
    }

    public void EmplaceChip(int id, Vector3 position, bool field = false)
    {
        if (id < 0 || id >= _chips.Length)
            return;

        _chips[id].Emplace(position, field);
    }

    public void ReturnChip(int id)
    {
        if (id < 0 || id >= _chips.Length)
            return;

        _chips[id].Return();
    }

    public void CheckCanReturnChip(int chipId)
    {
        OnCheckCanReturnChip?.Invoke(GameCore.GameUtils.MakeId(_id, chipId));
    }

    public void ReturnAllChips()
    {
        foreach (var chip in _chips)
            chip.Return();
    }
}

public class MockChip
{
    private int _id;
    private ChipColor _color;
    private GameObject _ingameInstance;

    public event Action<int> OnCheckCanReturn;
    public event Action<GameObject> OnEmplaced;
    public event Action OnReturned;

    public int Id
    {
        get => _id;
    }

    public MockChip(int id, ChipColor color)
    {
        _id = id;
        _color = color;
    }

    public void Emplace(Vector3 position, bool field = false)
    {
        GameObject chip = new GameObject("Chip");
        SpriteRenderer sr = chip.AddComponent<SpriteRenderer>();

        sr.sprite = AssetsManager.GetChip(_color, field);
        sr.sortingOrder = 7;
        sr.transform.localScale = new Vector3(2, 2, 1);

        chip.transform.position = position;

        _ingameInstance = chip;
        OnEmplaced?.Invoke(_ingameInstance);
        OnCheckCanReturn?.Invoke(_id);
    }

    public void Return()
    {
        if (_ingameInstance == null)
            return;

        UnityEngine.Object.Destroy(_ingameInstance);
        OnReturned?.Invoke();
    }
}