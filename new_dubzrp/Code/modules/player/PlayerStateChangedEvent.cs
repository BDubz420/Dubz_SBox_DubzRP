using Sandbox;
using NewRP.Modules.Player;

namespace NewRP.Modules.Player.Events;

public sealed class PlayerStateChangedEvent
{
    public PlayerComponent Player { get; }
    public string Reason { get; }

    public PlayerStateChangedEvent( PlayerComponent player, string reason = "" )
    {
        if (player == null || player.Data == null)
            return;

        Player = player;
        Reason = reason;

    }
}