using System.Linq;
using Sandbox;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class BringCommand : ChatCommand
{
    public override string Name => "bring";
    public override string Description => "Teleport a player to you";
    public override string Usage => "/bring <player>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /bring <player>" );
            return;
        }

        var search = args[0].ToLowerInvariant();
        var target = caller.Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault( p => p.PlayerName.ToLowerInvariant().Contains( search ) );

        if ( target == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        target.GameObject.WorldPosition = caller.GameObject.WorldPosition + caller.GameObject.WorldRotation.Forward * 100f;
        NotificationManager.Success( $"Brought {target.PlayerName} to you." );
    }
}
