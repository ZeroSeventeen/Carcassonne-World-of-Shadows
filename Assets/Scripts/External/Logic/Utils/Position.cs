namespace GameCore
{
    [System.Serializable]
    public struct Position
    {
        public int X;
        public int Y;
        public int Z;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
            Z = 0;
        }

        public bool Equals(Position other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Position other && Equals(other);

        public override int GetHashCode() => X.GetHashCode() ^ Y.GetHashCode();

        public static Position operator +(Position first, Position second)
        {
            return new Position(first.X + second.X, first.Y + second.Y);
        }
    }
}
