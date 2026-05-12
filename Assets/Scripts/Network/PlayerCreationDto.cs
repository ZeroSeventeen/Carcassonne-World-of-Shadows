using Mirror;
using GameCore;

public struct PlayerCreationDto : NetworkMessage
{
    public string Name;
    public ChipColor Color;
    public int DeviceId;

    public static PlayerCreationDto FromData(PlayerCreationData data)
    {
        return new PlayerCreationDto
        {
            Name = data.Name,
            Color = data.Color,
            DeviceId = data.DeviceId
        };
    }

    public PlayerCreationData ToData()
    {
        var result = new PlayerCreationData(Name, Color, DeviceId);
        return result;
    }
}

public struct ClientPlayersConfigMessage : NetworkMessage
{
    public int DeviceId;
    public PlayerCreationDto[] Players;
}
