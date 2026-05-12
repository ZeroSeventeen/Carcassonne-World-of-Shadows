using System;
using System.Collections.Generic;

namespace GameCore
{
    public class LayoutObject
    {
        private static int s_lastId = 0;

        public readonly LandscapeType type;

        private readonly int _id;
        private List<Cell> _positions;
        private List<Player> _owners;
        private List<Card> _occupiedCards;
        private Dictionary<Player, int> _chipsNumber;

        private int _numNeighbours = 0;
        private bool _finished = false;

        public event Action OnFinished;
        public event Action<LayoutObject> OnTransformated;
        public event Action<LayoutObject, LayoutObject> OnRefreshHighlighting;
        public event Action<IReadOnlyList<Player>> OnOwnerChanged;

        public int Id => _id;

        public IReadOnlyList<Cell> Positions => _positions;

        public IReadOnlyList<Card> OccupuedCards => _occupiedCards;

        public IReadOnlyDictionary<Player, int> ChipsNumber => _chipsNumber;

        public bool Finished => _finished;

        public int OwnersCount => _owners.Count;

        public IReadOnlyList<Player> Owners => _owners;

        public bool IsEmpty => _positions.Count == 0;

        public bool IsFree => _owners.Count == 0;

        public LayoutObject(LandscapeType type)
        {
            _id = s_lastId++;
            this.type = type;
            _positions = new List<Cell>();
            _owners = new List<Player>();
            _occupiedCards = new List<Card>();
            _chipsNumber = new Dictionary<Player, int>();
        }

        public LayoutObject(LandscapeType type, params LayoutObject[] mergingObjects) : this(type)
        {
            if (mergingObjects.Length > 0)
            {
                foreach (var obj in mergingObjects)
                {
                    obj.OnTransformated?.Invoke(this);

                    foreach (var pos in obj.Positions)
                        AddPosition(pos);

                    foreach (var playerChipPair in obj.ChipsNumber)
                    {
                        if (_chipsNumber.ContainsKey(playerChipPair.Key))
                            _chipsNumber[playerChipPair.Key] += playerChipPair.Value;
                        else
                            _chipsNumber[playerChipPair.Key] = playerChipPair.Value;
                    }

                    foreach (var card in obj.OccupuedCards)
                    {
                        if (!_occupiedCards.Contains(card))
                            _occupiedCards.Add(card);
                    }
                }

                CountOwners();
                OnRefreshHighlighting?.Invoke(this, this);
            }
        }

        internal void RefreshHighlighting()
        {
            OnRefreshHighlighting?.Invoke(null, this);
        }

        public void FinishIfFinished()
        {
            if (IsFinished())
            {
                OnRefreshHighlighting?.Invoke(this, null);
                Finish();
            }
        }

        public void AddPosition(Cell cell)
        {
            _positions.Add(cell);
        }

        public void RegisterOccupiedCard(Card card)
        {
            _occupiedCards.Add(card);
        }

        public bool OccupiesCardOnPosition(int x, int y)
        {
            foreach (var cell in _positions)
            {
                if (cell.cardX == x && cell.cardY == y)
                    return true;
            }

            return false;
        }

        public bool ContinuesObject(LayoutObject another)
        {
            if (!AreMergingTypes(type, another.type))
                return false;

            var thisBorder = GetBorderPositions();
            var anotherBorder = another.GetBorderPositions();

            int cityCounter = 0;

            foreach (var thisPos in thisBorder)
            {
                foreach (var otherPos in anotherBorder)
                {
                    if (type != LandscapeType.City)
                    {
                        if (Math.Abs(thisPos.AbsolutePosition.Item1 - otherPos.AbsolutePosition.Item1) +
                        Math.Abs(thisPos.AbsolutePosition.Item2 - otherPos.AbsolutePosition.Item2) <= 1)
                            return true;
                    }
                    else
                    {
                        if (Math.Abs(thisPos.AbsolutePosition.Item1 - otherPos.AbsolutePosition.Item1) +
                        Math.Abs(thisPos.AbsolutePosition.Item2 - otherPos.AbsolutePosition.Item2) <= 1)
                            cityCounter++;

                        if (cityCounter >= (GameUtils.LayoutSize - 1))
                            return true;
                    }
                }
            }

            return false;
        }

        public List<Cell> GetBorderPositions()
        {
            var result = new List<Cell>();

            foreach (var cell in _positions)
            {
                if (cell.relativeX == 0 || cell.relativeX == GameUtils.LayoutSize - 1 || cell.relativeY == 0 || cell.relativeY == GameUtils.LayoutSize - 1)
                    result.Add(cell);
            }

            return result;
        }

        public void EmplaceChips(Player player, int chipsNum)
        {
            if (_chipsNumber.ContainsKey(player))
                _chipsNumber[player] += chipsNum;
            else
                _chipsNumber.Add(player, chipsNum);

            CountOwners();
            OnRefreshHighlighting?.Invoke(null, this);
        }

        internal void CountOwners()
        {
            _owners.Clear();
            int maxChips = 0;

            foreach (var pair in _chipsNumber)
            {
                if (pair.Value > maxChips)
                    maxChips = pair.Value;
            }

            foreach (var pair in _chipsNumber)
            {
                if (pair.Value == maxChips)
                    _owners.Add(pair.Key);
            }
        }

        public void Finish(bool inTheEnd = false)
        {
            if (Finished)
                return;

            int points;

            if (inTheEnd)
                points = CountPointsInTheEnd();
            else
                points = CountPointsInGame();

            Finish(points);
        }

        public void Finish(int points)
        {
            OnFinished?.Invoke();

            foreach (var player in _owners)
                player.GetPoints(points, type);

            _finished = true;

            OnRefreshHighlighting?.Invoke(this, null);
        }

        private bool AreMergingTypes(LandscapeType first, LandscapeType second)
        {
            switch (first)
            {
                case LandscapeType.Field:
                case LandscapeType.Road:
                case LandscapeType.Monastery:
                    if (second == first)
                        return true;
                    else
                        return false;
                case LandscapeType.Barrier:
                    return false;
                case LandscapeType.City:
                case LandscapeType.CityWall:
                    if (second == LandscapeType.City || second == LandscapeType.CityWall)
                        return true;
                    else
                        return false;
                default:
                    return false;
            }
        }

        public bool IsFinished()
        {
            // Для поля - всегда false
            // Для монастыря - всегда false (у него своё событие)
            // Для города и дороги - нет такого, что позиция примыкает к краю карточки и в объекте нет карточки-соседа с соответствующей стороны

            if (type == LandscapeType.Field)
                return false;

            if (type == LandscapeType.Monastery)
            {
                if (_numNeighbours == 9)
                    return true;
                else
                    return false;
            }

            var edgePositions = new List<int>() { 0, GameUtils.LayoutSize - 1 };

            foreach (var pos in _positions)
            {
                if (type == LandscapeType.City && edgePositions.Contains(pos.relativeX) && edgePositions.Contains(pos.relativeY))
                    continue;

                // Сосед слева
                if (pos.relativeX == 0 && _occupiedCards.FindIndex((card) => card.X == pos.cardX - 1 && card.Y == pos.cardY) == -1)
                    return false;
                if (pos.relativeX == (GameUtils.LayoutSize - 1) && _occupiedCards.FindIndex((card) => card.X == pos.cardX + 1 && card.Y == pos.cardY) == -1)
                    return false;
                if (pos.relativeY == 0 && _occupiedCards.FindIndex((card) => card.X == pos.cardX && card.Y == pos.cardY + 1) == -1)
                    return false;
                if (pos.relativeY == (GameUtils.LayoutSize - 1) && _occupiedCards.FindIndex((card) => card.X == pos.cardX && card.Y == pos.cardY - 1) == -1)
                    return false;
            }

            return true;
        }

        internal int CountPointsInGame()
        {
            switch (type)
            {
                case LandscapeType.City:
                    return _occupiedCards.Count * GameUtils.PointsForFinishedCity;
                case LandscapeType.Road:
                    return _occupiedCards.Count * GameUtils.PointsForRoad;
                case LandscapeType.Monastery:
                    return 9;
                default:
                    return 0;
            }
        }

        internal int CountPointsInTheEnd()
        {
            switch (type)
            {
                case LandscapeType.City:
                    return _occupiedCards.Count * GameUtils.PointsForUnfinishedCity;
                case LandscapeType.Road:
                    return _occupiedCards.Count * GameUtils.PointsForRoad;
                case LandscapeType.Monastery:
                    return _numNeighbours;
                default:
                    return 0;
            }
        }

        public void ReactOnCardEmplaced(int cardId, Position newCardPosition, int _)
        {
            int thisX = _occupiedCards[0].X;
            int thisY = _occupiedCards[0].Y;

            if (Math.Abs(thisX - newCardPosition.X) <= 1 && Math.Abs(thisY - newCardPosition.Y) <= 1)
                AddNeighbours(1);

            if (IsFinished())
                Finish();
        }

        public void AddNeighbours(int neighboursCount)
        {
            _numNeighbours += neighboursCount;
        }

        public void RemoveOwner(Player player)
        {
            if (_owners == null || _chipsNumber == null || player == null)
                return;

            if (!_owners.Contains(player) && !_chipsNumber.ContainsKey(player))
                return;


            if (_owners.Contains(player))
                _owners.Remove(player);

            if (_chipsNumber.ContainsKey(player))
                _chipsNumber.Remove(player);

            CountOwners();
            RefreshHighlighting();
        }
    }
}
