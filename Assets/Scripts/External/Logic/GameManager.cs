using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    internal class GameManager
    {
        public CardsManager cardsManager;
        public PlayerManager playerManager;
        public LayoutObjectsManager objectsManager;
        public HighlighterManager highlighterManager;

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
        public event Action<int> OnNextCardChanged;
        public event Action<int> OnRemovedPlayer;
        public event Action<int, bool> OnSetDemiSpectator;

        public event Action<List<(string, IEnumerable<Cell>)>> OnSelectFromObjects;
        public event Action<int, Position, int> OnTilePlaced;

        public GameManager(CardsManager cm, PlayerManager pm, LayoutObjectsManager lom, HighlighterManager hm)
        {
            cardsManager = cm;
            playerManager = pm;
            objectsManager = lom;
            highlighterManager = hm;

            pm.OnPlayersReady += PrepareStart;
        }

        internal void PrepareStart()
        {
            SetupEvents();
            SetupStart();
        }

        internal virtual void SetupPlayers(List<PlayerCreationData> players)
        {
            playerManager.SetupPlayers(players);
        }

        public void RotateCurrentTile()
        {
            cardsManager.TransposeNext();
        }

        // При выборе объекта через диалог
        public void SelectObject(string type, IEnumerable<Cell> positions)
        {
            var selectedObject = objectsManager.FindObject(type, positions.ToList());
            OccupyObject(selectedObject);
        }

        public void Exit()
        {
            RestartGame();
        }

        public void NextCardChanged(int nextId)
        {
            OnNextCardChanged?.Invoke(nextId);
        }

        public void FinishTurn()
        {
            OnTurnFinished?.Invoke();
        }

        public void ChipEmplaced(string id, Cell position, bool field)
        {
            OnChipEmplaced?.Invoke(id, position, field);
        }

        public void ChipReturned(string id)
        {
            OnChipReturned?.Invoke(id);
        }

        public void CardEmplaced(int id, Position position, int rotationStage)
        {
            OnTilePlaced?.Invoke(id, position, rotationStage);
        }

        private void SetupEvents()
        {
            LogHub.OnGotLog += GotLog;
            cardsManager.OnCardsQueueChanged += ChangeCardsCount;

            cardsManager.OnResetSuitable += ResetSuitableHighlighting;
            GameUtils.OnSuitableHighlightingChanged += cardsManager.ResetHighlighters;
            highlighterManager.OnHighlightBig += HighlightBig;
            highlighterManager.OnHighlightSmall += HighlightSmall;

            playerManager.OnCurrentPlayerChanged += CurrentPlayerChanged;
            playerManager.BindInfoChangedEvents(PlayerScoreChanged, PlayerFreeChipsNumberChanged);
            playerManager.BindChipEvents(ChipEmplaced, ChipReturned);
            OnTurnFinished += playerManager.MakeMoveTransition;
            cardsManager.OnCardEmplaced += CardEmplaced;

            cardsManager.OnNextCardChanged += NextCardChanged;

            playerManager.OnAllPlayersRemoved += FinishGameWithoutPlayers;
        }

        private void FinishGameWithoutPlayers()
        {
            OnShouldExit?.Invoke();
        }

        private void GotLog(string log)
        {
            OnLogRegistered?.Invoke(log);
        }

        private void ChangeCardsCount(string currentStatistics)
        {
            OnActiveCardsCountChanged?.Invoke(currentStatistics);
        }

        private void CurrentPlayerChanged(Player currentPlayer)
        {
            OnCurrentPlayerChanged?.Invoke(currentPlayer.Id, currentPlayer.DeviceId);
        }

        private void PlayerScoreChanged(int playerId, int score)
        {
            OnPlayerScoreChanged?.Invoke(playerId, score);
        }

        private void PlayerFreeChipsNumberChanged(int playerId, int freeChipsNumber)
        {
            OnPlayerFreeChipsNumberChanged?.Invoke(playerId, freeChipsNumber);
        }

        private void ResetSuitableHighlighting(List<Position> oldPositions, List<Position> newPositions)
        {
            if (oldPositions != null && oldPositions.Count > 0)
            {
                highlighterManager.HighlightBig(oldPositions, new HighlighterModel(HighlighterType.Empty, HighlighterClass.Special));
            }

            highlighterManager.HighlightBig(newPositions, new HighlighterModel(HighlighterType.Suitable, HighlighterClass.Special));
        }

        private void HighlightSmall(IEnumerable<Position> positions, HighlighterModel highlighter, int objId)
        {
            OnHighlightSmall?.Invoke(positions, highlighter, objId);
        }

        private void HighlightBig(IEnumerable<Position> positions, HighlighterModel highlighter)
        {
            OnHighlightBig?.Invoke(positions, highlighter);
        }

        public void ActivateSuitableHighlighting()
        {
            ResetSuitableHighlighting(null, cardsManager.SuitablePositions.ToList());
        }

        public void SetupStart()
        {
            OnCurrentPlayerChanged?.Invoke(playerManager.CurrentPlayer.Id, playerManager.CurrentPlayer.DeviceId);
            OnActiveCardsCountChanged?.Invoke($"0 / {Card.MaxId}");
        }

        internal void HandleCardPlacing(Position pos)
        {
            if (cardsManager.CanEmplaceCard(pos))
            {
                LogHub.RegisterLog($"{playerManager.CurrentPlayer.Name} размещает тайл={cardsManager.NextCard.id}");
                cardsManager.EmplaceCard(pos);
                RefreshObjects(pos);

                if (playerManager.CurrentPlayer.CanEmplaceChip)
                {
                    var freeObjects = cardsManager.GetCardByPosition(pos).GetFreeObjects();
                    var objectsInfo = new List<(string, IEnumerable<Cell>)>();

                    foreach (var obj in freeObjects)
                    {
                        objectsInfo.Add((GameUtils.GetTypeNameRussian(obj.type), obj.Positions));
                    }

                    if (objectsInfo.Count != 0)
                        OnSelectFromObjects?.Invoke(objectsInfo);
                    else
                        FinishTurn();
                } else
                {
                    FinishTurn();
                }

                cardsManager.CheckNextSuitable();

                var nextCard = cardsManager.NextCard;

                if (nextCard == null)
                {
                    OnTurnFinished += HandleEndgame;
                }
            }
        }

        public void HandleEndgame()
        {
            objectsManager.FinishAll();
            OnGameFinished?.Invoke(playerManager.GetScoreReport());
        }

        private void RefreshObjects(Position newCardPosition)
        {
            var oldObjects = cardsManager.CollectNeighbourObjects(newCardPosition);
            var newObjects = cardsManager.GetObjectsByPosition(newCardPosition);
            var neighbourCards = cardsManager.GetNeighbours(newCardPosition);

            if (neighbourCards.Count == 0)
            {
                cardsManager.GetCardByPosition(newCardPosition).RewriteObjects(newObjects);
                objectsManager.AddObjects(newObjects.ToArray());

                foreach (var obj in newObjects)
                    obj.OnRefreshHighlighting += highlighterManager.RefreshHighlighting;

                return;
            }

            var finalObjects = new List<LayoutObject>(newObjects);

            foreach (var newObj in newObjects)
            {
                newObj.OnRefreshHighlighting += highlighterManager.RefreshHighlighting;

                if (newObj.type == LandscapeType.Monastery)
                {
                    objectsManager.AddObjects(newObj);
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
                mergedObject.OnRefreshHighlighting += highlighterManager.RefreshHighlighting;
                mergedObject.RefreshHighlighting();
                mergedObject.FinishIfFinished();

                // Удалить старые объекты из oldObjects, с их карточек и из пула LayoutObjectsManager

                mergingObjects.Remove(newObj);

                foreach (var obj in mergingObjects)
                {
                    oldObjects.Remove(obj);
                    finalObjects.Remove(obj);

                    foreach (var card in obj.OccupuedCards)
                        card.Objects.Remove(obj);

                    objectsManager.RemoveObjects(mergingObjects.ToArray());
                }

                // Удалить новый кусочек объекта из списка текущей карточки

                finalObjects.Remove(newObj);

                // Добавить новый объект на все причастные карточки, включая новую, в пул LayoutObjectsManager и в список oldObjects

                foreach (var card in mergedObject.OccupuedCards)
                {
                    if (!card.Equals(cardsManager.GetCardByPosition(newCardPosition)))
                        card.Objects.Add(mergedObject);
                }

                finalObjects.Add(mergedObject);
                objectsManager.AddObjects(mergedObject);
                oldObjects.Add(mergedObject);
            }

            cardsManager.GetCardByPosition(newCardPosition).RewriteObjects(finalObjects);
        }

        public void OccupyObject(LayoutObject obj)
        {
            if (obj == null)
                return;

            obj.EmplaceChips(playerManager.CurrentPlayer, 1);
            playerManager.CurrentPlayer.EmplaceChip(obj);


            if (obj.IsFinished())
                obj.Finish();

            FinishTurn();
        }

        public void InvokeNextCard()
        {
            cardsManager.InvokeNextCard();
        }

        public void InvokeNextPlayer()
        {
            OnCurrentPlayerChanged?.Invoke(playerManager.CurrentPlayer.Id, playerManager.CurrentPlayer.DeviceId);
        }

        internal virtual void RemovePlayer(int id)
        {
            var player = playerManager.GetPlayerWithId(id);
            playerManager.RemovePlayer(id);
            objectsManager.RemoveOwner(player);

            if (playerManager.Players.Count > 0)
                OnRemovedPlayer?.Invoke(id);
        }

        protected void InvokeRemovePlayer(int id)
        {
            OnRemovedPlayer?.Invoke(id);
        }

        internal void SetDemiSpectator(int id, bool isDemiSpectator)
        {
            playerManager.SetDemiSpectator(id, isDemiSpectator);
            OnSetDemiSpectator?.Invoke(id, isDemiSpectator);
        }

        internal virtual void RestartGame()
        {
            // Сбросить CardsHandler, UIManager, LOManager, PlayerManager
            cardsManager.Restart();
            objectsManager.Restart();
            playerManager.Restart();

            OnTurnFinished -= HandleEndgame;

            OnGameRestarted?.Invoke();
            InvokeNextPlayer();
            InvokeNextCard();
        }

        internal virtual void ClearGame()
        {
            cardsManager.Clear();
            objectsManager.Restart();
            playerManager.Clear();
        }

        protected void InvokeGameRestarted()
        {
            OnGameRestarted?.Invoke();
        }
    }
}
