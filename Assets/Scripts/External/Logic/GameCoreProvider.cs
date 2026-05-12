using System;
using System.Collections.Generic;

namespace GameCore
{
    public class GameCoreProvider
    {
        private GameManager _gameManager;

        public event Action<string> OnLogRegistered;
        public event Action<string> OnActiveCardsCountChanged;
        public event Action<string, Cell, bool> OnChipEmplaced;
        public event Action<string> OnChipReturned;
        public event Action<int, int> OnPlayerScoreChanged;
        public event Action<int, int> OnPlayerFreeChipsNumberChanged;
        public event Action<int, int> OnCurrentPlayerChanged;
        public event Action OnTurnFinished;
        public event Action<Dictionary<int, (string, int)>> OnGameFinished;
        public event Action OnShouldExit;
        public event Action OnGameRestarted;
        public event Action<IEnumerable<Position>, HighlighterModel, int> OnHighlightSmall;
        public event Action<IEnumerable<Position>, HighlighterModel> OnHighlightBig;
        public event Action OnClearSmall;
        public event Action  OnClearBig;
        public event Action<int> OnNextCardChanged;
        public event Action<int> OnRemovedPlayer;
        public event Action<int, bool> OnSetDemiSpectator;

        public event Action<List<(string, IEnumerable<Cell>)>> OnSelectFromObjects;
        public event Action<int, Position, int> OnTilePlaced;

        public GameCoreProvider()
        {
            LoadLandscape(AssetsManager.Landscape);

            var lom = new LayoutObjectsManager();
            var pm = new PlayerManager();
            var cm = new CardsManager();
            var hm = new HighlighterManager();

            _gameManager = new GameManager(cm, pm, lom, hm);
            SetupEvents();
        }

        public void SetupPlayers(List<PlayerCreationData> players)
        {
            _gameManager.SetupPlayers(players);
        }

        public void LoadLandscape(string text)
        {
            LandscapeDictionary.Instance.LoadFromJsonString(text);
        }

        public void NextCardChanged(int id)
        {
            OnNextCardChanged?.Invoke(id);
        }

        public void RotateCurrentTile()
        {
            _gameManager.RotateCurrentTile();
        }

        public void TryPlaceTile(Position pos)
        {
            _gameManager.HandleCardPlacing(pos);
        }

        // При выборе объекта через диалог
        public void SelectObject(string type, IEnumerable<Cell> positions)
        {
            _gameManager.SelectObject(type, positions);
        }

        public void Exit()
        {
            _gameManager.Exit();
        }

        public void FinishTurn()
        {
            _gameManager.FinishTurn();
        }

        private void SetupEvents()
        {
            _gameManager.OnChipEmplaced += ChipEmplaced;
            _gameManager.OnChipReturned += ChipReturned;
            _gameManager.OnTilePlaced += TilePlaced;
            _gameManager.OnLogRegistered += GotLog;
            _gameManager.OnActiveCardsCountChanged += ChangeCardsCount;
            _gameManager.OnCurrentPlayerChanged += CurrentPlayerChanged;
            _gameManager.OnPlayerScoreChanged += PlayerScoreChanged;
            _gameManager.OnPlayerFreeChipsNumberChanged += PlayerFreeChipsNumberChanged;
            _gameManager.OnHighlightSmall += HighlightSmall;
            _gameManager.OnHighlightBig += HighlightBig;
            _gameManager.OnGameFinished += GameFinished;
            _gameManager.OnGameRestarted += GameRestarted;
            _gameManager.OnNextCardChanged += NextCardChanged;
            _gameManager.OnSelectFromObjects += SelectFromObjects;
            _gameManager.OnRemovedPlayer += PlayerRemoved;
            _gameManager.OnSetDemiSpectator += SetDemiSpectator;
            _gameManager.OnShouldExit += HandleShouldExit;
        }

        public void HandleShouldExit()
        {
            OnShouldExit?.Invoke();
        }

        public void SelectFromObjects(List<(string, IEnumerable<Cell>)> objects)
        {
            OnSelectFromObjects?.Invoke(objects);
        }

        public void GameFinished(Dictionary<int, (string, int)> results)
        {
            OnGameFinished?.Invoke(results);
        }

        internal void TrySetDemiSpectator(int id, bool isDemiSpectator)
        {
            _gameManager.SetDemiSpectator(id, isDemiSpectator);
        }

        public void GameRestarted()
        {
            OnGameRestarted?.Invoke();
        }

        public void ChipEmplaced(string id, Cell position, bool field)
        {
            OnChipEmplaced?.Invoke(id, position, field);
        }

        public void ChipReturned(string id)
        {
            OnChipReturned?.Invoke(id);
        }

        public void TilePlaced(int id, Position position, int rotationStage)
        {
            OnTilePlaced?.Invoke(id, position, rotationStage);
        }

        private void GotLog(string log)
        {
            OnLogRegistered?.Invoke(log);
        }

        private void ChangeCardsCount(string currentStatistics)
        {
            OnActiveCardsCountChanged?.Invoke(currentStatistics);
        }
        private void CurrentPlayerChanged(int currentPlayerId, int currentPlayerDeviceId)
        {
            OnCurrentPlayerChanged?.Invoke(currentPlayerId, currentPlayerDeviceId);
        }

        private void PlayerScoreChanged(int playerId, int score)
        {
            OnPlayerScoreChanged?.Invoke(playerId, score);
        }

        private void PlayerFreeChipsNumberChanged(int playerId, int freeChipsNumber)
        {
            OnPlayerFreeChipsNumberChanged?.Invoke(playerId, freeChipsNumber);
        }

        private void HighlightSmall(IEnumerable<Position> positions, HighlighterModel highlighter, int objId)
        {
            OnHighlightSmall?.Invoke(positions, highlighter, objId);
        }

        private void HighlightBig(IEnumerable<Position> positions, HighlighterModel highlighter)
        {
            OnHighlightBig?.Invoke(positions, highlighter);
        }

        public void InvokeNextCard()
        {
            _gameManager.InvokeNextCard();
        }

        public void InvokeNextPlayer()
        {
            _gameManager.InvokeNextPlayer();
        }

        public void ActivateSuitableHighlighting()
        {
            _gameManager.ActivateSuitableHighlighting();
        }

        public void RemovePlayer(int id)
        {
            _gameManager.RemovePlayer(id);
        }

        public void PlayerRemoved(int id)
        {
            OnRemovedPlayer?.Invoke(id);
        }

        public void ForceGameFinish()
        {
            _gameManager.HandleEndgame();
        }

        public void SetDemiSpectator(int id, bool isDemiSpectator)
        {
            OnSetDemiSpectator?.Invoke(id, isDemiSpectator);
        }

        public void ClearGame()
        {
            _gameManager.ClearGame();
        }

        public void Restart()
        {
            _gameManager.RestartGame();
        }
    }
}
