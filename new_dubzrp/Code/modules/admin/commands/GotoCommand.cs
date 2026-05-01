using System.Linq;
using Sandbox;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class GotoCommand : ChatCommand
{
    public override string Name => "goto";
    public override string Description => "Teleport to a player";
    public override string Usage => "/goto <player>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /goto <player>" );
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

        caller.GameObject.WorldPosition = target.GameObject.WorldPosition + target.GameObject.WorldRotation.Forward * 100f;
        NotificationManager.Success( $"Teleported to {target.PlayerName}." );
    }
}
