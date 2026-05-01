using NewRP.Framework.Core;
using NewRP.Framework.Events;
using NewRP.Framework.Modules;
using NewRP.Modules.Player;

namespace NewRP.Modules.Damage;

public class DamageModule : GameModule
{
    protected override void Initialize()
    {
        EventBus.Subscribe<DamageEvent>( OnDamage );
        BootLog.Module( Id, "Binding damage event listeners" );
    }

    protected override void Shutdown()
    {
        EventBus.Unsubscribe<DamageEvent>( OnDamage );
    }

    private void OnDamage( DamageEvent ev )
    {
        if ( !Sandbox.Networking.IsHost )
            return;

        if ( ev?.Target is null || ev.Amount <= 0f )
            return;

        var player = ev.Target.Components.Get<PlayerComponent>();

        if ( player?.Data == null )
            return;

        player.Data.TakeDamage( ev.Amount );
    }
}