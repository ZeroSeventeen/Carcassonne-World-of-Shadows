using System.Collections.Generic;

namespace GameCore.Nine
{
    class PlayerManagerNine : PlayerManager
    {
        internal override void SetupPlayers(List<PlayerCreationData> players)
        {
            _players = new List<Player>();

            for (int i = 0; i < players.Count; i++)
            {
                var player = new PlayerNine(
                    players[i].Name,
                    players[i].Color,
                    players[i].Id,
                    players[i].DeviceId);

                _players.Add(player);
            }

            if (_players.Count > 0)
                _currentPlayerId = _players[0].Id;
            _playersNumber = _players.Count;

            InvokePlayersReady();
        }
    }
}
