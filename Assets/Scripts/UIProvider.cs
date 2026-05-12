using System;
using GameCore;
using System.Collections.Generic;
using UnityEngine;

public class UIProvider : MonoBehaviour
{
    private int _deviceId;
    public int DeviceId
    {
        get
        {
            return _deviceId;
        }
        set
        {
            _deviceId = value;
            UIManager.DeviceId = value;
        }
    }

    public UIManager UIManager;
    public HighlighterManager highlighterManager;
    public ChipObjectsManager chipsManager;
    private HighlighterFilter _filter;

    public event Action OnRotateCard;
    public event Action<Position> OnTryEmplaceCard;
    public event Action<string, IEnumerable<Cell>> OnSelectObject;
    public event Action OnShouldRestart;
    public event Action OnShouldReturnToMenu;
    public event Action<bool> OnHighlightAll;
    public event Action<int> OnHighlightPlayer;
    public event Action<int> OnRefreshHighlightingForPlayer;
    public event Action<int> OnChangeHighlightedPlayer;
    public event Action OnTurnFinished;
    public event Action<string> OnCheckCanReturnChip;
    public event Action OnActivateSuitableHighlighting;
    public event Action<int> OnShouldRemovePlayer;
    public event Action OnAllLocalPlayersRemoved;
    public event Action<int, bool> OnTrySetDemiSpectator;
    public event Action OnExit;

    private void SetupEvents()
    {
        UIManager.OnRotateCard += RotateCard;
        UIManager.OnTryEmplaceCard += TryEmplaceCard;
        UIManager.OnSelectObject += SelectObject;
        UIManager.OnShouldRestart += ShouldRestart;
        UIManager.OnTurnFinished += TurnFinished;
        UIManager.OnActivateSuitableHighlighting += ActivateSuitableHighlighting;
        UIManager.OnShouldRemovePlayer += ShouldRemovePlayer;
        UIManager.OnAllLocalPlayersRemoved += AllLocalPlayersRemoved;
        UIManager.OnTrySetDemiSpectator += TrySetDemiSpectator;
        UIManager.OnShouldReturnToMenu += ShouldReturnToMenu;
        UIManager.OnExit += HandleExit;
    }

    public void SetupPlayers(List<PlayerCreationData> players)
    {
        chipsManager.SetupPlayers(players);
        UIManager.SetupPanels();
        SetupFilter();

        UIManager.DeviceId = DeviceId;
    }

    private void SetupFilter()
    {
        _filter = new HighlighterFilter(highlighterManager, chipsManager.Players);
        UIManager.SetFilter(_filter);
        SetupEvents();
    }

    public void UpdateHighlighting(IEnumerable<Position> positions, HighlighterModel hl, int objId)
    {
        _filter.UpdateHighlighting(positions, hl, objId);
    }

    public void EmplaceTile(int id, Position position, int rotationStage)
    {
        UIManager.EmplaceTile(id, position, rotationStage);
    }

    public void ChangeNextCard(int id)
    {
        UIManager.ChangeNextCard(id);
    }

    public void SelectFromObjects(List<(string, IEnumerable<Cell>)> freeObjects)
    {
        UIManager.SelectFromObjects(freeObjects);
    }

    public void EmplaceChip(string chipId, Cell position, bool field = false)
    {
        UIManager.EmplaceChip(chipId, position, field);
    }

    public void ReturnChip(string chipId)
    {
        UIManager.ReturnChip(chipId);
    }

    public void PlayerScoreChanged(int id, int newScore)
    {
        UIManager.PlayerScoreChanged(id, newScore);
    }

    public void PlayerFreeChipsNumberChanged(int id, int newChipsNumber)
    {
        UIManager.PlayerFreeChipsNumberChanged(id, newChipsNumber);
    }

    public void CurrentPlayerChanged(int id, int deviceId)
    {
        UIManager.CurrentPlayerChanged(id, deviceId);
    }

    public void RegisterLog(string log)
    {
        UIManager.RegisterLog(log);
    }

    public void ChangeActiveCardsCount(string newStatistics)
    {
        UIManager.ChangeActiveCardsCount(newStatistics);
    }

    public void HighlightBig(IEnumerable<Position> positions, HighlighterModel hl)
    {
        UIManager.HighlightBig(positions, hl);
    }

    public void FinishGame(Dictionary<int, (string, int)> results)
    {
        UIManager.FinishGame(results);
    }

    private void RotateCard()
    {
        OnRotateCard?.Invoke();
    }

    private void TryEmplaceCard(Position position)
    {
        OnTryEmplaceCard?.Invoke(position);
    }

    private void SelectObject(string id, IEnumerable<Cell> cells)
    {
        OnSelectObject?.Invoke(id, cells);
    }

    private void ShouldRestart()
    {
        OnShouldRestart?.Invoke();
    }

    private void ShouldReturnToMenu()
    {
        OnShouldReturnToMenu?.Invoke();
    }

    private void TurnFinished()
    {
        OnTurnFinished?.Invoke();
    }

    private void ActivateSuitableHighlighting()
    {
        OnActivateSuitableHighlighting?.Invoke();
    }

    public void RemovePlayer(int id)
    {
        UIManager.RemovePlayer(id);
    }

    private void ShouldRemovePlayer(int id)
    {
        OnShouldRemovePlayer?.Invoke(id);
    }

    private void AllLocalPlayersRemoved()
    {
        OnAllLocalPlayersRemoved?.Invoke();
    }

    private void TrySetDemiSpectator(int id, bool isDemiSpectator)
    {
        OnTrySetDemiSpectator?.Invoke(id, isDemiSpectator);
    }

    public void SetDemiSpectator(int id, bool isDemiSpectator)
    {
        UIManager.SetDemiSpectator(id, isDemiSpectator);
    }

    public void HandleGameRestarted()
    {
        UIManager.HandleGameRestarted();
        _filter.HandleRestart();
        highlighterManager.HandleRestart();
    }

    public void HandleExit()
    {
        OnExit?.Invoke();
    }
}
