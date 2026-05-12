using System.Collections.Generic;

namespace GameCore
{
    public static class PlayersConfigHolder
    {
        // public static List<PlayerCreationData> Players = new List<PlayerCreationData>();
        public static List<PlayerCreationData> Players;

        public static void AddPlayers(List<PlayerCreationData> players)
        {
            if (Players == null)
                Players = new List<PlayerCreationData>();

            Players.AddRange(players);
        }
    }

    [System.Serializable]
    public struct PlayerCreationData
    {
        private static int s_lastId = 0;
        
        public int Id;
        public string Name;
        public ChipColor Color;
        public int DeviceId;

        public PlayerCreationData(string name, ChipColor color, int deviceId)
        {
            Id = s_lastId++;
            Name = name;
            Color = color;
            DeviceId = deviceId;
        }
    }
}
