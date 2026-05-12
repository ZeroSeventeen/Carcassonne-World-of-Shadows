using GameCore;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public UIProvider UIProvider;
    private GameCoreProvider _gameCoreProvider;

    void Start()
    {
        _gameCoreProvider = new GameCoreProvider();
        _gameCoreProvider.SetupPlayers(PlayersConfigHolder.Players);
        UIProvider.SetupPlayers(PlayersConfigHolder.Players);

        // Связать всё
        UIProvider.OnRotateCard += _gameCoreProvider.RotateCurrentTile;
        UIProvider.OnTryEmplaceCard += _gameCoreProvider.TryPlaceTile;
        UIProvider.OnSelectObject += _gameCoreProvider.SelectObject;
        UIProvider.OnShouldRestart += _gameCoreProvider.GameRestarted;
        UIProvider.OnTurnFinished += _gameCoreProvider.FinishTurn;
        UIProvider.OnActivateSuitableHighlighting += _gameCoreProvider.ActivateSuitableHighlighting;
        UIProvider.OnShouldRemovePlayer += _gameCoreProvider.RemovePlayer;
        UIProvider.OnTrySetDemiSpectator += _gameCoreProvider.TrySetDemiSpectator;
        UIProvider.OnExit += _gameCoreProvider.ClearGame;

        _gameCoreProvider.OnHighlightSmall += UIProvider.UpdateHighlighting;

        _gameCoreProvider.OnTilePlaced += UIProvider.EmplaceTile;
        _gameCoreProvider.OnNextCardChanged += UIProvider.ChangeNextCard;
        _gameCoreProvider.OnSelectFromObjects += UIProvider.SelectFromObjects;
        _gameCoreProvider.OnChipEmplaced += UIProvider.EmplaceChip;
        _gameCoreProvider.OnChipReturned += UIProvider.ReturnChip;
        _gameCoreProvider.OnPlayerScoreChanged += UIProvider.PlayerScoreChanged;
        _gameCoreProvider.OnPlayerFreeChipsNumberChanged += UIProvider.PlayerFreeChipsNumberChanged;
        _gameCoreProvider.OnCurrentPlayerChanged += UIProvider.CurrentPlayerChanged;

        _gameCoreProvider.OnLogRegistered += UIProvider.RegisterLog;
        _gameCoreProvider.OnActiveCardsCountChanged += UIProvider.ChangeActiveCardsCount;

        _gameCoreProvider.OnHighlightBig += UIProvider.HighlightBig;

        _gameCoreProvider.OnGameFinished += UIProvider.FinishGame;

        _gameCoreProvider.OnSetDemiSpectator += UIProvider.SetDemiSpectator;
        _gameCoreProvider.OnRemovedPlayer += UIProvider.RemovePlayer;

        _gameCoreProvider.OnShouldExit += HandleShouldExitLocal;

        _gameCoreProvider.InvokeNextCard();
        _gameCoreProvider.InvokeNextPlayer();
    }

    private void HandleShouldExitLocal()
    {
        Debug.Log("[GameController] HandleShouldExitLocal: no players left in local game, going to MainMenu");
        NavigationManager.ToMainMenu();
    }
}
