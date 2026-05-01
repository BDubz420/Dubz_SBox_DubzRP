using NewRP.Modules.Player;

namespace NewRP.Modules.Player.Events;

public sealed class PlayerDamagedEvent
{
    public PlayerComponent Player { get; }
    public float Amount { get; }
    public float NewHealth { get; }

    public PlayerDamagedEvent(PlayerComponent player, float amount, float newHealth)
    {
        Player = player;
        Amount = amount;
        NewHealth = newHealth;
    }
}