using NewRP.Modules.Player;

namespace NewRP.Modules.Player.Events;

public sealed class PlayerRespawnedEvent
{
    public PlayerComponent Player { get; }

    public PlayerRespawnedEvent(PlayerComponent player)
    {
        Player = player;
    }
}