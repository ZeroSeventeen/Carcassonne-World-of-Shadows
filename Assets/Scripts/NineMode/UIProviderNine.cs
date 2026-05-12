using System;
using System.Collections.Generic;
using UnityEngine;

public class UIProviderNine : MonoBehaviour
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
            playerManager.SetDeviceId(value);
        }
    }

    public UIManagerNine UIManager;
    public LocalPlayerManager playerManager;

    public event Action<Dictionary<GameCore.Position, (int, int)>, int> OnCheckLayout;
    public event Action OnShouldRestart;
    public event Action OnShouldReturnToMenu;
    public event Action<int> OnShouldRemovePlayer;
    public event Action OnAllLocalPlayersRemoved;
    public event Action<int, bool> OnTrySetDemiSpectator;

    public void SetCardsForPlayer(int playerId, int[] cardsId)
    {
        UIManager.SetCardsForPlayer(playerId, cardsId);
    }

    public void HandleAccept(int id, int score)
    {
        playerManager.SetPlayerFinished(id);
        SetScore(id, score);
        UIManager.SetStatus(id, NineStatus.Ready);

        if (playerManager.GetPlayer(id).DeviceId == DeviceId)
        {
            playerManager.MakeMoveTransition();
        }
    }

    private void SetScore(int id, int score)
    {
        UIManager.SetScore(id, score);
    }

    public void ShowError(int id, string message)
    {
        if (playerManager.GetPlayer(id).DeviceId == DeviceId)
            UIManager.ShowError(message);
        
        UIManager.SetStatus(id, NineStatus.Rejected);
    }

    public void HandleGameFinished(Dictionary<int, (string, int)> results)
    {
        UIManager.ShowResults(results);
    }

    private void HandleCheckLayout(Dictionary<GameCore.Position, (int, int)> fieldConfig, int playerId)
    {
        OnCheckLayout?.Invoke(fieldConfig, playerId);
    }

    private void SetupEvents()
    {
        UIManager.OnCheckLayout += HandleCheckLayout;
        playerManager.OnCurrentPlayerChanged += UIManager.ResetSceneForPlayer;
        playerManager.OnAllFinished += UIManager.ShowEndgame;

        UIManager.OnShouldRestart += HandleShouldRestart;
        UIManager.OnShouldReturnToMenu += HandleShouldReturn;

        UIManager.OnShouldRemovePlayer += ShouldRemovePlayer;
        UIManager.OnAllLocalPlayersRemoved += AllLocalPlayersRemoved;
        UIManager.OnTrySetDemiSpectator += TrySetDemiSpectator;
    }

    public void SetupPlayers(List<GameCore.PlayerCreationData> players)
    {
        playerManager.SetupPlayers(players);
        playerManager.SetDeviceId(DeviceId);
        SetupEvents();

        UIManager.SetupCards();
        UIManager.SetupPanels(DeviceId);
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

    public void Restart()
    {
        UIManager.Restart();
        playerManager.Restart();
    }

    public void Return()
    {
    }

    private void HandleShouldRestart()
    {
        OnShouldRestart?.Invoke();
    }

    private void HandleShouldReturn()
    {
        OnShouldReturnToMenu?.Invoke();
    }
}
