using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public class PlayerManager
    {
        protected int _playersNumber;

        // private Player[] _players;
        protected List<Player> _players;
        protected int _currentPlayerId;

        public event Action<Player> OnCurrentPlayerChanged;
        internal event Action OnPlayersReady;
        internal event Action OnAllPlayersRemoved;

        public Player CurrentPlayer => GetPlayerWithId(_currentPlayerId);

        public string CurrentPlayerName => CurrentPlayer.Name;

        internal IReadOnlyList<Player> Players => _players;

        public PlayerManager()
        {
            // InitializePlayers();
        }

        internal virtual void SetupPlayers(List<PlayerCreationData> players)
        {
            // _players = new Player[players.Count];
            _players = new List<Player>();


            for (int i = 0; i < players.Count; i++)
            {
                var player = new Player(
                    players[i].Name,
                    players[i].Color,
                    players[i].Id,
                    players[i].DeviceId);
                // _players[i] = player;
                _players.Add(player);
            }

            if (_players.Count > 0)
                _currentPlayerId = _players[0].Id;
            // _playersNumber = _players.Length;
            _playersNumber = _players.Count;

            OnPlayersReady?.Invoke();
        }

        protected void InvokePlayersReady()
        {
            OnPlayersReady?.Invoke();
        }

        internal void RemovePlayer(int id)
        {
            int targetIndex = IndexOfPlayerWithId(id);

            if (targetIndex < 0)
                return;

            // _players[targetIndex] = null;
            _players.RemoveAt(targetIndex);
            CountCurrentPlayer();
        }

        private int IndexOfPlayerWithId(int id)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i] != null && _players[i].Id == id)
                    return i;
            }

            return -1;
        }

        internal Player GetPlayerWithId(int id)
        {
            int index = IndexOfPlayerWithId(id);

            if (index < 0)
                return null;
            else
                return _players[index];
        }

        /*private void InitializePlayers()
        {
            ChipColor[] colors = { ChipColor.Blue, ChipColor.Cyan, ChipColor.Green, ChipColor.Purple, ChipColor.Yellow, ChipColor.Orange, ChipColor.Red };

            if (PlayersConfigHolder.Players == null || PlayersConfigHolder.Players.Count == 0)
            {
                *//*_players = new Player[2];
                _players[0] = new Player("Игрок 1", ChipColor.Blue, 0, 0);
                _players[1] = new Player("Игрок 2", ChipColor.Cyan, 1, 0);*//*
                _players = new List<Player>();
                _players.Add(new Player("Игрок 1", ChipColor.Blue, 0, 0));
                _players.Add(new Player("Игрок 2", ChipColor.Cyan, 1, 0));
            }
            else
            {
                // _players = new Player[PlayersConfigHolder.Players.Count];
                _players = new List<Player>();

                for (int i = 0; i < PlayersConfigHolder.Players.Count; i++)
                {
                    var player = new Player(
                        PlayersConfigHolder.Players[i].Name, 
                        PlayersConfigHolder.Players[i].Color, 
                        PlayersConfigHolder.Players[i].Id, 
                        PlayersConfigHolder.Players[i].DeviceId);
                    // _players[i] = player;
                    _players.Add(player);
                }
            }

            _currentPlayerId = 0;
            _playersNumber = _players.Count;
        }*/

        public void CheckCanReturnChip(int playerId, int chipId)
        {
            GetPlayerWithId(playerId).CheckCanReturnChip(chipId);
            // _players[playerId].CheckCanReturnChip(chipId);
        }

        public void MakeMoveTransition()
        {
            if (_players.Count == 0)
            {
                OnAllPlayersRemoved?.Invoke();
                return;
            }

            if (_players.Count == 1 && _players[0].IsDemiSpectator)
            {
                _currentPlayerId = _players[0].Id;
                return;
            }

            do
            {
                UnityEngine.Debug.Log($"[PM]: Searching for non-spectator");
                int currentIndex = _players.IndexOf(CurrentPlayer);
                currentIndex = (currentIndex + 1) % _players.Count;
                _currentPlayerId = _players[currentIndex].Id;
            } while (CurrentPlayer.IsDemiSpectator);

            // _currentPlayerId = (_currentPlayerId + 1) % _players.Count;
            OnCurrentPlayerChanged?.Invoke(CurrentPlayer);
        }

        public Dictionary<int, (string, int)> GetScoreReport()
        {
            var report = new Dictionary<int, (string, int)>();

            foreach (var player in _players)
                report.Add(player.Id, (player.Name, player.Score));

            return report;
        }

        public void BindInfoChangedEvents(Action<int, int> scoreChangesCallback, Action<int, int> freeChipsNumberChangedCallback)
        {
            if (scoreChangesCallback == null || freeChipsNumberChangedCallback == null)
                return;

            foreach (var player in _players)
            {
                player.OnScoreChanged += scoreChangesCallback;
                player.OnFreeChipsNumberChanged += freeChipsNumberChangedCallback;
            }
        }

        public void BindChipEvents(Action<string, Cell, bool> employCallback, Action<string> returnCallback)
        {
            foreach (var player in _players)
                player.BindChipEvents(employCallback, returnCallback);
        }

        internal void SetDemiSpectator(int id, bool isDemiSpectator)
        {
            var player = GetPlayerWithId(id);

            if (player == null)
                return;

            player.IsDemiSpectator = isDemiSpectator;

            if (!isDemiSpectator)
                CountCurrentPlayer();
        }

        public void Restart()
        {
            if (_players == null || _players.Count == 0)
                return;

            foreach (var player in _players)
                player.Restart();

            _currentPlayerId = _players[0].Id;
            _playersNumber = _players.Count;
        }

        public void Clear()
        {
            _players.Clear();
            _currentPlayerId = 0;
            _playersNumber = 0;
        }

        public void CountCurrentPlayer()
        {
            if (_currentPlayerId < 0 || _currentPlayerId >= _players.Count)
            {
                UnityEngine.Debug.Log($"[PM]: Move transition");
                MakeMoveTransition();
            }
        }

        protected void InvokeOnCurrentPlayerChanged()
        {
            // CountCurrentPlayer();
            // UnityEngine.Debug.Log($"[PM]: Current player is {CurrentPlayer.Id}");
            OnCurrentPlayerChanged?.Invoke(CurrentPlayer);
        }
    }
}
