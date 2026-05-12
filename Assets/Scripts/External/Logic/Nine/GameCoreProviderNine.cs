using System;
using System.Collections.Generic;

namespace GameCore.Nine
{
    class GameCoreProviderNine
    {
        private GameManagerNine _gameManager;

        public event Action<int, int> OnReportAccepted;
        public event Action<int, string> OnReportRejected;
        public event Action<Dictionary<int, (string, int)>> OnGameFinished;
        public event Action OnShouldExit;
        public event Action<int, int[]> OnSetCardsForPlayer;
        public event Action OnGameRestarted;
        public event Action OnGameCleared;
        public event Action<int> OnRemovedPlayer;
        public event Action<int, bool> OnSetDemiSpectator;

        public GameCoreProviderNine()
        {
            LoadLandscape(AssetsManager.Landscape);

            var lom = new LayoutObjectsManager();
            var pm = new PlayerManagerNine();
            var cm = new CardsManagerNine();
            var hm = new HighlighterManager();

            _gameManager = new GameManagerNine(cm, pm, lom, hm);
            SetupEvents();
        }

        public void SetRandomRate(int randomRate)
        {
            _gameManager.SetRandomRate(randomRate);
        }

        public void CheckReport(Dictionary<Position, (int, int)> fieldConfig, int playerId)
        {
            _gameManager.CheckReport(fieldConfig, playerId);
        }

        public void SetupPlayers(List<PlayerCreationData> players)
        {
            _gameManager.SetupPlayers(players);
        }

        private void SetupEvents()
        {
            _gameManager.OnReportAccepted += HandleReportAccepted;
            _gameManager.OnReportRejected += HandleReportRejected;
            _gameManager.OnGameFinished += HandleGameFinished;
            _gameManager.OnSetCardsForPlayer += HandleSetCardsForPlayer;
            _gameManager.OnGameRestarted += HandleGameRestarted;
            _gameManager.OnGameCleared += HandleGameCleared;
            _gameManager.OnRemovedPlayer += PlayerRemoved;
            _gameManager.OnSetDemiSpectator += SetDemiSpectator;
            _gameManager.OnShouldExit += HandleShouldExit;
        }

        public void LoadLandscape(string text)
        {
            LandscapeDictionary.Instance.LoadFromJsonString(text);
        }

        private void HandleReportAccepted(int id, int score)
        {
            OnReportAccepted?.Invoke(id, score);
        }

        private void HandleReportRejected(int id, string message)
        {
            OnReportRejected?.Invoke(id, message);
        }

        private void HandleGameFinished(Dictionary<int, (string, int)> results)
        {
            OnGameFinished?.Invoke(results);
        }

        private void HandleSetCardsForPlayer(int playerId, int[] cards)
        {
            OnSetCardsForPlayer?.Invoke(playerId, cards);
        }

        public void RestartGame()
        {
            _gameManager.RestartGame();
        }

        public void ClearGame()
        {
            _gameManager.ClearGame();
        }

        private void HandleGameRestarted()
        {
            OnGameRestarted?.Invoke();
        }

        private void HandleGameCleared()
        {
            OnGameCleared?.Invoke();
        }

        public void RemovePlayer(int id)
        {
            _gameManager.RemovePlayer(id);
        }

        public void PlayerRemoved(int id)
        {
            OnRemovedPlayer?.Invoke(id);
        }

        public void InterruptGame()
        {
            _gameManager.InterruptGame();
        }

        public void TrySetDemiSpectator(int id, bool isDemiSpectator)
        {
            _gameManager.SetDemiSpectator(id, isDemiSpectator);
        }

        public void SetDemiSpectator(int id, bool isDemiSpectator)
        {
            OnSetDemiSpectator?.Invoke(id, isDemiSpectator);
        }

        public void ForceGameFinish()
        {
            InterruptGame();
        }

        public void HandleShouldExit()
        {
            OnShouldExit?.Invoke();
        }
    }
}
