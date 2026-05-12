using System;
using System.Collections.Generic;

namespace GameCore.Nine
{
    class CardsManagerNine : CardsManager
    {
        private Random _random = new Random();

        private Card[] _cards;

        public CardsManagerNine()
        {
            PrepareCards();
        }

        public override void PrepareCards()
        {
            Card.ClearLastId();
            _cards = new Card[Card.MaxId];
            var cardsTmp = new List<Card>();

            for (int i = 0; i < Card.MaxId; i++)
            {
                var newCard = new Card();
                newCard.Prepare();
                cardsTmp.Add(newCard);
            }

            for (int i = 0; i < Card.MaxId; i++)
            {
                _cards[i] = cardsTmp[i];
            }

            var ids = new int[_cards.Length];

            for (int i = 0; i < _cards.Length; i++)
                ids[i] = _cards[i].id;
        }

        public bool CanEmplaceCard(Board board, Card card, Position cellPosition, bool isFirst)
        {
            // Условия размещения:
            // 1. В указанном месте пусто
            // 2. Если это не первая карточка, есть хотя бы один сосед
            // 3. Возможна стыковка со всеми соседями

            if (card == null)
                return false;

            bool isCellFree = board.GetTile(cellPosition) == null;

            if (!isCellFree)
                return false;

            var rightNeighbour = board.GetTile(cellPosition + new Position(1, 0));
            var leftNeighbour = board.GetTile(cellPosition + new Position(-1, 0));
            var topNeighbour = board.GetTile(cellPosition + new Position(0, 1));
            var bottomNeighbour = board.GetTile(cellPosition + new Position(0, -1));

            bool matchesWithNeighbours = true;

            if (rightNeighbour != null && !card.MatchesWith(rightNeighbour, CardsMatchingMode.Right))
                matchesWithNeighbours = false;

            if (leftNeighbour != null && !card.MatchesWith(leftNeighbour, CardsMatchingMode.Left))
                matchesWithNeighbours = false;

            if (topNeighbour != null && !card.MatchesWith(topNeighbour, CardsMatchingMode.Top))
                matchesWithNeighbours = false;

            if (bottomNeighbour != null && !card.MatchesWith(bottomNeighbour, CardsMatchingMode.Bottom))
                matchesWithNeighbours = false;

            return isCellFree &&  matchesWithNeighbours;
        }

        public void EmplaceCard(Board board, Card card, Position cellPosition)
        {
            if (board.GetTile(cellPosition) == null)
            {
                card.SetTilemapPosition(cellPosition.X, cellPosition.Y);

                var newObjects = card.FindObjects();

                foreach (var obj in newObjects)
                {
                    if (obj.type == LandscapeType.Monastery)
                    {
                        OnCardEmplaced += obj.ReactOnCardEmplaced;
                        obj.AddNeighbours(CountCardsAroundPosition(board, cellPosition));
                    }
                }

                card.RewriteObjects(newObjects);
                board.SetTile(cellPosition, card);

                InvokeCardEmplaced(card.id, cellPosition, 0);
            }
        }

        public int CountCardsAroundPosition(Board board, Position position)
        {
            int count = 0;

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (board.GetTile(position + new Position(i, j)) != null)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public List<LayoutObject> CollectNeighbourObjects(Board board, Position cellPosition)
        {
            var result = new List<LayoutObject>();

            Card[] neighbours = {
                board.GetTile(cellPosition + new Position(1, 0)),
                board.GetTile(cellPosition + new Position(-1, 0)),
                board.GetTile(cellPosition + new Position(0, 1)),
                board.GetTile(cellPosition + new Position(0, -1)),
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

        public List<LayoutObject> GetObjectsByPosition(Board board, Position cellPosition)
        {
            return board.GetTile(cellPosition).Objects;
        }

        internal List<Card> GetNeighbours(Board board, Position cellPosition)
        {
            var result = new List<Card>();

            Card[] neighbours = {
                board.GetTile(cellPosition + new Position(1, 0)),
                board.GetTile(cellPosition + new Position(-1, 0)),
                board.GetTile(cellPosition + new Position(0, 1)),
                board.GetTile(cellPosition + new Position(0, -1))
            };

            for (int i = 0; i < neighbours.Length; i++)
            {
                if (neighbours[i] != null)
                    result.Add(neighbours[i]);
            }

            return result;
        }

        internal Card GetCard(int id) => _cards[id - 1].GetMockCopy();

        public Card GetCardByPosition(Board board, Position position) => board.GetTile(position);

        internal int[] GetNCards(int n)
        {
            var ids = new HashSet<int>();
            var res = new int[n];

            while (ids.Count < n)
            {
                ids.Add(_random.Next(1, Card.MaxId));
            }

            int index = 0;

            foreach (var id in ids)
            {
                res[index++] = id;
            }

            return res;
        }

        internal int[] GetNCardsWithBase(int n, int[] baseCards)
        {
            if (baseCards.Length >= n)
                return baseCards;

            var ids = new HashSet<int>();

            foreach (var id in baseCards)
                ids.Add(id);

            while (ids.Count < n)
            {
                ids.Add(_random.Next(1, Card.MaxId));
            }

            int index = 0;
            int[] res = new int[n];

            foreach (var id in ids)
            {
                res[index++] = id;
            }

            return res;
        }
    }
}
