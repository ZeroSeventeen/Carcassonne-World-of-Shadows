using System;
using System.Collections.Generic;

namespace GameCore.Nine
{
    class GameManagerNine : GameManager
    {
        private const int PointsPerNine = 5;

        private Dictionary<int, bool> _playersReported;
        private new CardsManagerNine cardsManager;
        private new PlayerManagerNine playerManager;

        private int _randomRate = 9;
        private bool _isGameInProcess = true;

        private Dictionary<int, int[]> _cardsForPlayers;

        internal event Action<int, int> OnReportAccepted;
        internal event Action<int, string> OnReportRejected;
        internal new event Action<Dictionary<int, (string, int)>> OnGameFinished;
        internal event Action<int, int[]> OnSetCardsForPlayer;
        internal event Action OnGameCleared;

        public GameManagerNine(CardsManagerNine cm, PlayerManagerNine pm, LayoutObjectsManager lom, HighlighterManager hm) : base(cm, pm, lom, hm)
        {
            cardsManager = cm;
            playerManager = pm;
            _playersReported = new Dictionary<int, bool>();
            _cardsForPlayers = new Dictionary<int, int[]>();
        }

        internal void SetRandomRate(int randomRate)
        {
            if (randomRate < 0 || randomRate > 9)
                return;

            _randomRate = randomRate;
        }

        internal void CheckReport(Dictionary<Position, (int, int)> fieldConfig, int playerId)
        {
            if (!_isGameInProcess)
                return;

            var board = new Board();
            var lom = new LayoutObjectsManager();
            var player = playerManager.GetPlayerWithId(playerId);

            if (player == null)
                OnReportRejected?.Invoke(playerId, $"Несуществующий игрок id {playerId}");

            player.ClearScore();

            bool isFirst = true;

            if (!CheckNeighbours(fieldConfig))
            {
                OnReportRejected?.Invoke(playerId, "Невозможная конфигурация поля: есть карточки без соседей");
                (player as PlayerNine).ClearScore();
                return;
            }

            foreach (var pair in fieldConfig)
            {
                bool cardPlacingResult = TryHandleCardPlacing(board, pair.Key, playerId, pair.Value.Item1, pair.Value.Item2, isFirst, lom);
                isFirst = false;

                if (!cardPlacingResult)
                {
                    OnReportRejected?.Invoke(playerId, "Невозможная конфигурация поля");
                    (player as PlayerNine).ClearScore();
                    return;
                }
            }

            // Всё получилось
            lom.OccupyAll(player);

            if (fieldConfig.Count == 9 && IsNine(board))
                player.GetPoints(PointsPerNine, LandscapeType.Barrier);

            _playersReported[playerId] = true;
            OnReportAccepted?.Invoke(player.Id, player.Score);

            if (AllReported())
            {
                OnGameFinished?.Invoke(playerManager.GetScoreReport());
            }
        }

        internal bool TryHandleCardPlacing(Board board, Position pos, int playerId, int cardId, int rotStep, bool isFirst, LayoutObjectsManager lom)
        {
            var card = cardsManager.GetCard(cardId);
            card.TransposeLayout(rotStep);

            var player = playerManager.GetPlayerWithId(playerId);

            if (player == null)
                return false;

            if (cardsManager.CanEmplaceCard(board, card, pos, isFirst))
            {
                cardsManager.EmplaceCard(board, card, pos);
                RefreshObjects(board, pos, lom);

                return true;
            }
            else
            {
                return false;
            }
        }

        internal override void SetupPlayers(List<PlayerCreationData> players)
        {
            base.SetupPlayers(players);
            _playersReported = new Dictionary<int, bool>();
            GetCardsForPlayers();
            SetCardsForPlayers();

            foreach (var p in players)
            {
                _playersReported.Add(p.Id, false);
            }
        }

        private bool AllReported()
        {
            foreach (var pair in _playersReported)
            {
                if (!pair.Value)
                    return false;
            }

            return true;
        }

        private void RefreshObjects(Board board, Position newCardPosition, LayoutObjectsManager lom)
        {
            var oldObjects = cardsManager.CollectNeighbourObjects(board, newCardPosition);
            var newObjects = cardsManager.GetObjectsByPosition(board, newCardPosition);
            var neighbourCards = cardsManager.GetNeighbours(board, newCardPosition);

            if (neighbourCards.Count == 0)
            {
                cardsManager.GetCardByPosition(board, newCardPosition).RewriteObjects(newObjects);
                lom.AddObjects(newObjects.ToArray());

                return;
            }

            var finalObjects = new List<LayoutObject>(newObjects);

            foreach (var newObj in newObjects)
            {
                if (newObj.type == LandscapeType.Monastery)
                {
                    lom.AddObjects(newObj);
                    continue;
                }

                // Определить, с какими объектами сливается (весь список => + список причастных карточек)

                var mergingObjects = new List<LayoutObject>();
                var participatingCards = new List<Card>();

                foreach (var oldObj in oldObjects)
                {
                    if (newObj.ContinuesObject(oldObj))
                    {
                        mergingObjects.Add(oldObj);

                        foreach (var card in neighbourCards)
                        {
                            if (!participatingCards.Contains(card) && oldObj.OccupiesCardOnPosition(card.X, card.Y))
                                participatingCards.Add(card);
                        }
                    }
                }

                // Создать новый объект-объединение
                mergingObjects.Add(newObj);
                var mergedObject = new LayoutObject(newObj.type, mergingObjects.ToArray());
                mergedObject.FinishIfFinished();

                // Удалить старые объекты из oldObjects, с их карточек и из пула LayoutObjectsManager

                mergingObjects.Remove(newObj);

                foreach (var obj in mergingObjects)
                {
                    oldObjects.Remove(obj);
                    finalObjects.Remove(obj);

                    foreach (var card in obj.OccupuedCards)
                        card.Objects.Remove(obj);

                    lom.RemoveObjects(mergingObjects.ToArray());
                }

                // Удалить новый кусочек объекта из списка текущей карточки

                finalObjects.Remove(newObj);

                // Добавить новый объект на все причастные карточки, включая новую, в пул LayoutObjectsManager и в список oldObjects

                foreach (var card in mergedObject.OccupuedCards)
                {
                    if (!card.Equals(cardsManager.GetCardByPosition(board, newCardPosition)))
                        card.Objects.Add(mergedObject);
                }

                finalObjects.Add(mergedObject);
                lom.AddObjects(mergedObject);
                oldObjects.Add(mergedObject);
            }

            cardsManager.GetCardByPosition(board, newCardPosition).RewriteObjects(finalObjects);
        }

        private void GetCardsForPlayers()
        {
            _cardsForPlayers.Clear();
            int activeCards = 9;
            int additionalCards = 2;
            int totalCards = activeCards + additionalCards;

            if (_randomRate < activeCards)
            {
                var baseCards = cardsManager.GetNCards(activeCards - _randomRate);

                foreach (var p in playerManager.Players)
                {
                    var cards = cardsManager.GetNCardsWithBase(totalCards, baseCards);
                    _cardsForPlayers.Add(p.Id, cards);
                }
            }
            else
            {
                foreach (var p in playerManager.Players)
                    _cardsForPlayers.Add(p.Id, cardsManager.GetNCards(totalCards + additionalCards));
            }
        }

        private void SetCardsForPlayers()
        {
            foreach (var pair in _cardsForPlayers)
            {
                OnSetCardsForPlayer?.Invoke(pair.Key, pair.Value);
            }
        }

        private bool IsNine(Board board)
        {
            var bounds = board.CellBounds;
            int height = Math.Abs(bounds.yMax - bounds.yMin) + 1;
            int width = Math.Abs(bounds.xMax - bounds.xMin) + 1;

            return (height == 3 && width == 3);
        }

        private bool CheckNeighbours(Dictionary<Position, (int, int)> fieldConfig)
        {
            var positions = new List<Position>();

            foreach (var kvp in fieldConfig)
                positions.Add(kvp.Key);

            foreach (var entry in fieldConfig)
            {
                if (!HasNeighboursInList(entry.Key, positions))
                    return false;
            }

            return true;
        }

        private bool HasNeighboursInList(Position pos, List<Position> positions)
        {
            var right = pos + new Position(1, 0);
            var left = pos + new Position(-1, 0);
            var top = pos + new Position(0, 1);
            var bottom = pos + new Position(0, -1);

            if (positions.Contains(right) || positions.Contains(left) || positions.Contains(top) || positions.Contains(bottom))
                return true;
            else
                return false;
        }

        internal override void RestartGame()
        {
            _isGameInProcess = true;
            GetCardsForPlayers();
            SetCardsForPlayers();
            _playersReported.Clear();

            foreach (var p in playerManager.Players)
            {
                _playersReported.Add(p.Id, false);
            }

            playerManager.Restart();
            InvokeGameRestarted();
        }

        internal override void ClearGame()
        {
            _isGameInProcess = true;
            _playersReported.Clear();
            _cardsForPlayers.Clear();
        }

        internal override void RemovePlayer(int id)
        {
            var player = playerManager.GetPlayerWithId(id);
            playerManager.RemovePlayer(id);
            _playersReported.Remove(id);
            InvokeRemovePlayer(id);

            if (AllReported())
            {
                _isGameInProcess = false;
                OnGameFinished?.Invoke(playerManager.GetScoreReport());
            }
        }

        internal void InterruptGame()
        {
            _isGameInProcess = false;
            OnGameFinished?.Invoke(playerManager.GetScoreReport());
        }
    }
}
