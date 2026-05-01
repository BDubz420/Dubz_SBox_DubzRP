using NewRP.Modules.Player;

namespace NewRP.Modules.Damage;

public class DamageEvent
{
    public PlayerComponent Target { get; }
    public float Amount { get; }

    public DamageEvent(PlayerComponent target, float amount)
    {
        Target = target;
        Amount = amount;
    }
}