using System.Collections.Generic;

namespace GameCore
{
    public class Board
    {
        private readonly Dictionary<Position, Card> _cells = new Dictionary<Position, Card>();
        
        private int _xMax = -1000;
        private int _yMax = -1000;
        private int _yMin = 1000;
        private int _xMin = 1000;

        public Bounds CellBounds
        {
            get => new Bounds(_xMax, _xMin, _yMax, _yMin);
        }

        public bool HasTile(Position pos) => _cells.ContainsKey(pos);

        public Card GetTile(Position pos) =>
            _cells.TryGetValue(pos, out var card) ? card : null;

        public void SetTile(Position pos, Card card)
        {
            _cells[pos] = card;

            if (pos.X > _xMax)
                _xMax = pos.X;
            if (pos.X < _xMin)
                _xMin = pos.X;
            if (pos.Y > _yMax)
                _yMax = pos.Y;
            if (pos.Y < _yMin)
                _yMin = pos.Y;
        }

        public IEnumerable<KeyValuePair<Position, Card>> GetAllTiles() => _cells;

        public void Clear()
        {
            _cells.Clear();
        }

        public struct Bounds
        {
            public int xMax;
            public int xMin;
            public int yMax;
            public int yMin;

            public Bounds(int xMax, int xMin, int yMax, int yMin)
            {
                this.xMax = xMax;
                this.xMin = xMin;
                this.yMax = yMax;
                this.yMin = yMin;
            }
        }
    }
}
