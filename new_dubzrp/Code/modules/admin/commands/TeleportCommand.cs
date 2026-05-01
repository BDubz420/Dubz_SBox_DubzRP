using System.Linq;
using Sandbox;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class TeleportCommand : ChatCommand
{
    public override string Name => "tp";
    public override string Description => "Teleport to where you're looking";
    public override string Usage => "/tp";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( caller == null ) return;

        var cam = caller.Scene.Camera;
        if ( cam == null ) return;

        var trace = caller.Scene.Trace
            .Ray( cam.WorldPosition, cam.WorldPosition + cam.WorldRotation.Forward * 5000f )
            .IgnoreGameObject( caller.GameObject )
            .Run();

        if ( !trace.Hit )
        {
            NotificationManager.Error( "No valid teleport location found." );
            return;
        }

        caller.GameObject.WorldPosition = trace.HitPosition + Vector3.Up * 10f;
        NotificationManager.Success( "Teleported!" );
    }
}

public sealed class BringCommand : ChatCommand
{
    public override string Name => "bring";
    public override string Description => "Bring a player to your location";
    public override string Usage => "/bring <player>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /bring <player>" );
            return;
        }

        var target = PlayerModule.All.FirstOrDefault( p =>
            p.PlayerName != null &&
            p.PlayerName.Contains( args[0], System.StringComparison.OrdinalIgnoreCase ) );

        if ( target == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        target.GameObject.WorldPosition = caller.GameObject.WorldPosition + caller.GameObject.WorldRotation.Forward * 100f;
        NotificationManager.Success( $"Brought {target.PlayerName} to you." );
    }
}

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

        var target = PlayerModule.All.FirstOrDefault( p =>
            p.PlayerName != null &&
            p.PlayerName.Contains( args[0], System.StringComparison.OrdinalIgnoreCase ) );

        if ( target == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        caller.GameObject.WorldPosition = target.GameObject.WorldPosition + Vector3.Up * 10f;
        NotificationManager.Success( $"Teleported to {target.PlayerName}." );
    }
}
