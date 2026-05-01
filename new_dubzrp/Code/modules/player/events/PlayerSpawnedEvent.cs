using NewRP.Modules.Player;

namespace NewRP.Modules.Player.Events;

public sealed class PlayerSpawnedEvent
{
    public PlayerComponent Player { get; }

    public PlayerSpawnedEvent(PlayerComponent player)
    {
        Player = player;
    }
}