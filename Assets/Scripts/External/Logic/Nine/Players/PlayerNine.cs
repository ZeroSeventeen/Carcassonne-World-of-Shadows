namespace GameCore.Nine
{
    class PlayerNine : Player
    {
        public override int MaxChips => 100;

        public PlayerNine(string name, ChipColor chipColor, int id, int deviceId) : base(name, chipColor, id, deviceId) { }
    }
}
