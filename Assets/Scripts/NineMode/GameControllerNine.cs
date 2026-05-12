using GameCore.Nine;
using UnityEngine;

public class GameControllerNine : MonoBehaviour
{
    public UIProviderNine UIProvider;
    private GameCoreProviderNine _gameCoreProvider;

    void Awake()
    {
        _gameCoreProvider = new GameCoreProviderNine();
        _gameCoreProvider.SetRandomRate(LobbyGameModeHolder.RandomRate);

        UIProvider.OnCheckLayout += _gameCoreProvider.CheckReport;
        UIProvider.OnShouldRestart += _gameCoreProvider.RestartGame;
        UIProvider.OnShouldReturnToMenu += _gameCoreProvider.ClearGame;
        UIProvider.OnShouldRemovePlayer += _gameCoreProvider.RemovePlayer;
        UIProvider.OnTrySetDemiSpectator += _gameCoreProvider.TrySetDemiSpectator;

        _gameCoreProvider.OnReportAccepted += UIProvider.HandleAccept;
        _gameCoreProvider.OnReportRejected += UIProvider.ShowError;
        _gameCoreProvider.OnSetCardsForPlayer += UIProvider.SetCardsForPlayer;
        _gameCoreProvider.OnGameFinished += UIProvider.HandleGameFinished;
        _gameCoreProvider.OnGameRestarted += UIProvider.Restart;
        _gameCoreProvider.OnGameCleared += UIProvider.Return;
        _gameCoreProvider.OnSetDemiSpectator += UIProvider.SetDemiSpectator;
        _gameCoreProvider.OnRemovedPlayer += UIProvider.RemovePlayer;

        _gameCoreProvider.SetupPlayers(GameCore.PlayersConfigHolder.Players);
        UIProvider.SetupPlayers(GameCore.PlayersConfigHolder.Players);
    }
}
