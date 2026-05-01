using NewRP.Modules.Player;

namespace NewRP.Modules.Player.Events;

public sealed class PlayerDiedEvent
{
    public PlayerComponent Player { get; }

    public PlayerDiedEvent(PlayerComponent player)
    {
        Player = player;
    }
}