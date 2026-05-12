using UnityEngine;

public static class ClientDisconnectState
{
    public static DisconnectReason LastReason { get; private set; } = DisconnectReason.None;

    public static void SetReason(DisconnectReason reason)
    {
        if (LastReason == DisconnectReason.None || reason == DisconnectReason.ExitToMenu)
        {
            LastReason = reason;
            Debug.Log($"[ClientDisconnectState] LastReason set to {reason}");
        }
    }

    public static void Reset()
    {
        LastReason = DisconnectReason.None;
        Debug.Log("[ClientDisconnectState] LastReason reset to None");
    }
}