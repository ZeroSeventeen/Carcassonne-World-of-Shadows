namespace GameCore
{
    [System.Serializable]
    public struct Cell
    {
        public readonly int relativeX;
        public readonly int relativeY;
        public int cardX;
        public int cardY;

        public (int, int) AbsolutePosition
        {
            get
            {
                int signX = cardX >= 0 ? 1 : -1;
                int signY = cardY >= 0 ? 1 : -1;

                int absX = signX > 0 ?
                    GameUtils.LayoutSize * cardX + signX * relativeX :
                    GameUtils.LayoutSize * cardX + relativeX;
                int absY = signY > 0 ?
                    GameUtils.LayoutSize * cardY + signY * (GameUtils.LayoutSize - relativeY) - 1 :
                    GameUtils.LayoutSize * cardY + (GameUtils.LayoutSize - relativeY) - 1;

                return (absX, absY);
            }
        }

        public Cell(int relX, int relY, int cardX, int cardY)
        {
            relativeX = relX;
            relativeY = relY;
            this.cardX = cardX;
            this.cardY = cardY;
        }

        public void SetCardPosition(int cardX, int cardY)
        {
            this.cardX = cardX;
            this.cardY = cardY;
        }

        public bool Equals(Cell other) => relativeX == other.relativeX && relativeY == other.relativeY && cardX == other.cardX && cardY == other.cardY;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);

        public override int GetHashCode() => AbsolutePosition.GetHashCode();
    }
}
