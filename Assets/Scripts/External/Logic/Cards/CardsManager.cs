using System;
using System.Collections.Generic;

namespace GameCore
{
    public class CardsManager
    {
        private Board _board;

        public event Action<string> OnCardsQueueChanged;
        public event Action<int, Position, int> OnCardEmplaced;
        public event Action<List<Position>, List<Position>> OnResetSuitable;
        public event Action<int> OnNextCardChanged;

        private Queue<Card> _cards;
        private float _rotationStep = -90f;
        private int _rotationStage = 0;
        private List<Position> _highlighted;
        private List<Position> _suitable;

        internal IReadOnlyList<Position> SuitablePositions => _suitable;

        internal Card NextCard
        {
            get
            {
                if (_cards.Count == 0)
                {
                    return null;
                }
                else
                {
                    return _cards.Peek();
                }
            }
        }

        public CardsManager()
        {
            _highlighted = new List<Position>();
            _board = new Board();
            PrepareCards();
        }

        public virtual void PrepareCards()
        {
            Card.ClearLastId();
            _cards = new Queue<Card>();
            var cardsTmp = new List<Card>();

            for (int i = 0; i < Card.MaxId; i++)
            {
                var newCard = new Card();
                newCard.Prepare();
                cardsTmp.Add(newCard);
            }

            cardsTmp.Shuffle();

            foreach (var card in cardsTmp)
            {
                _cards.Enqueue(card);
            }
        }

        public void TransposeNext()
        {
            if (NextCard == null)
                return;

            NextCard.TransposeLayout(1);
            _rotationStage = (_rotationStage + 1) % 4;
            OnResetSuitable?.Invoke(_highlighted, CollectSuitable());
        }

        public bool CanEmplaceCard(Position cellPosition)
        {
            return (CanEmplaceCard(NextCard, cellPosition));
        }

        public bool CanEmplaceCard(Card card, Position cellPosition)
        {
            // Условия размещения:
            // 1. В указанном месте пусто
            // 2. Если это не первая карточка, есть хотя бы один сосед
            // 3. Возможна стыковка со всеми соседями

            if (card == null)
                return false;

            bool isCellFree = _board.GetTile(cellPosition) == null;
            bool isFirst = IsCardFirst();

            if (!isCellFree)
                return false;

            var rightNeighbour = _board.GetTile(cellPosition + new Position(1, 0));
            var leftNeighbour = _board.GetTile(cellPosition + new Position(-1, 0));
            var topNeighbour = _board.GetTile(cellPosition + new Position(0, 1));
            var bottomNeighbour = _board.GetTile(cellPosition + new Position(0, -1));


            bool hasNeighbours = (rightNeighbour != null) || (leftNeighbour != null) || (topNeighbour != null) || (bottomNeighbour != null);
            bool matchesWithNeighbours = true;

            if (rightNeighbour != null && !card.MatchesWith(rightNeighbour, CardsMatchingMode.Right))
                matchesWithNeighbours = false;

            if (leftNeighbour != null && !card.MatchesWith(leftNeighbour, CardsMatchingMode.Left))
                matchesWithNeighbours = false;

            if (topNeighbour != null && !card.MatchesWith(topNeighbour, CardsMatchingMode.Top))
                matchesWithNeighbours = false;

            if (bottomNeighbour != null && !card.MatchesWith(bottomNeighbour, CardsMatchingMode.Bottom))
                matchesWithNeighbours = false;

            return isCellFree && (isFirst || hasNeighbours) && matchesWithNeighbours;
        }

        public void InvokeNextCard()
        {
            OnNextCardChanged?.Invoke(_cards.Peek().id);
        }

        private bool IsCardFirst()
        {
            return _cards.Count == Card.MaxId;
        }

        public void EmplaceCard(Position cellPosition)
        {
            if (_board.GetTile(cellPosition) == null && _cards.Count > 0)
            {
                Card cardToEmplace = _cards.Dequeue();

                if (_cards.Count > 0)
                    OnNextCardChanged?.Invoke(_cards.Peek().id);

                cardToEmplace.SetTilemapPosition(cellPosition.X, cellPosition.Y);

                var newObjects = cardToEmplace.FindObjects();

                foreach (var obj in newObjects)
                {
                    if (obj.type == LandscapeType.Monastery)
                    {
                        OnCardEmplaced += obj.ReactOnCardEmplaced;
                        obj.AddNeighbours(CountCardsAroundPosition(cellPosition));
                    }
                }

                cardToEmplace.RewriteObjects(newObjects);

                _board.SetTile(cellPosition, cardToEmplace);
                cardToEmplace.RotationAngle = _rotationStage * _rotationStep;

                OnCardEmplaced?.Invoke(cardToEmplace.id, cellPosition, _rotationStage);
                _rotationStage = 0;

                int usedCards = Card.MaxId - _cards.Count;
                OnCardsQueueChanged?.Invoke($"{usedCards} / {Card.MaxId}");
                OnResetSuitable?.Invoke(_highlighted, CollectSuitable());
            }
        }

        public List<LayoutObject> CollectNeighbourObjects(Position cellPosition)
        {
            var result = new List<LayoutObject>();

            Card[] neighbours = {
            _board.GetTile(cellPosition + new Position(1, 0)),
            _board.GetTile(cellPosition + new Position(-1, 0)),
            _board.GetTile(cellPosition + new Position(0, 1)),
            _board.GetTile(cellPosition + new Position(0, -1)),
        };

            for (int i = 0; i < neighbours.Length; i++)
            {
                if (neighbours[i] == null)
                    continue;

                foreach (var obj in neighbours[i].Objects)
                {
                    if (!result.Contains(obj))
                        result.Add(obj);
                }
            }

            return result;
        }

        public List<Card> GetNeighbours(Position cellPosition)
        {
            var result = new List<Card>();

            Card[] neighbours = {
            _board.GetTile(cellPosition + new Position(1, 0)),
            _board.GetTile(cellPosition + new Position(-1, 0)),
            _board.GetTile(cellPosition + new Position(0, 1)),
            _board.GetTile(cellPosition + new Position(0, -1))
        };

            for (int i = 0; i < neighbours.Length; i++)
            {
                if (neighbours[i] != null)
                    result.Add(neighbours[i]);
            }

            return result;
        }

        public List<LayoutObject> GetObjectsByPosition(Position cellPosition)
        {
            return _board.GetTile(cellPosition).Objects;
        }

        public Card GetCardByPosition(Position position) => _board.GetTile(position);

        public int CountCardsAroundPosition(Position position)
        {
            int count = 0;

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (_board.GetTile(position + new Position(i, j)) != null)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private List<Position> CollectSuitable()
        {
            var suitable = new List<Position>();

            if (IsCardFirst() || _cards.Count == 0)
                return suitable;

            var mapBounds = _board.CellBounds;
            mapBounds.xMax += 1;
            mapBounds.xMin -= 1;
            mapBounds.yMax += 1;
            mapBounds.yMin -= 1;

            for (int i = mapBounds.xMin; i <= mapBounds.xMax; i++)
            {
                for (int j = mapBounds.yMin; j <= mapBounds.yMax; j++)
                {
                    var pos = new Position(i, j);

                    if (CanEmplaceCard(pos))
                    {
                        _highlighted.Add(pos);
                        suitable.Add(pos);
                    }
                }
            }

            _suitable = suitable;
            return suitable;
        }

        private List<Position> CollectSuitableForMock(Card cardToPlace)
        {
            var suitable = new List<Position>();

            if (IsCardFirst() || _cards.Count == 0)
                return suitable;

            var mapBounds = _board.CellBounds;
            mapBounds.xMax += 1;
            mapBounds.xMin -= 1;
            mapBounds.yMax += 1;
            mapBounds.yMin -= 1;

            for (int i = mapBounds.xMin; i <= mapBounds.xMax; i++)
            {
                for (int j = mapBounds.yMin; j <= mapBounds.yMax; j++)
                {
                    var pos = new Position(i, j);

                    if (CanEmplaceCard(cardToPlace, pos))
                    {
                        suitable.Add(pos);
                    }
                }
            }

            return suitable;
        }

        public void ResetHighlighters()
        {
            OnResetSuitable?.Invoke(_highlighted, CollectSuitable());
        }

        private bool IsNextSuitable()
        {
            Card nextMock = NextCard.GetMockCopy();
            var allSuitable = new List<Position>();

            for (int i = 0; i < 4; i++)
            {
                allSuitable.AddRange(CollectSuitableForMock(nextMock));
                nextMock.TransposeLayout(1);
            }

            return allSuitable.Count > 0;
        }

        private void TakeNextToTheEnd()
        {
            var next = _cards.Dequeue();

            if (_cards.Count > 0)
                _cards.Enqueue(next);
        }

        public void CheckNextSuitable()
        {
            if (_cards.Count == 0)
            {
                return;
            }
            else if (_cards.Count == 1)
            {
                if (!IsNextSuitable())
                    _cards.Dequeue();
            }
            else
            {
                int attemptsCounter = 0;

                while (!IsNextSuitable())
                {
                    if (attemptsCounter >= _cards.Count)
                    {
                        _cards.Clear();
                        return;
                    }

                    TakeNextToTheEnd();
                    attemptsCounter++;
                }
            }

            OnNextCardChanged?.Invoke(_cards.Peek().id);
        }

        protected void InvokeCardEmplaced(int cardId, Position position, int rotationStage)
        {
            OnCardEmplaced?.Invoke(cardId, position, rotationStage);
        }

        public void Restart()
        {

            Card.Restart();

            // Пересобрать колоду карточек
            PrepareCards();

            // Почистить тайлмэп
            _board.Clear();
        }

        internal void Clear()
        {
            Card.Restart();
            _board.Clear();
        }
    }
}
