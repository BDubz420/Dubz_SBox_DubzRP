using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class KickCommand : ChatCommand
{
    public override string Name => "kick";
    public override string Description => "Kick a player from the server";
    public override string Usage => "/kick <player> [reason]";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /kick <player> [reason]" );
            return;
        }

        var target = FindPlayer( args[0] );
        if ( target == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        var reason = args.Length > 1 ? string.Join( " ", args.Skip( 1 ) ) : "Kicked by admin";
        ChatManager.SendSystemMessage( $"{target.PlayerName} was kicked: {reason}", "#F87171" );
        AdminService.KickPlayer( target, reason );
    }

    private static PlayerComponent FindPlayer( string nameFragment )
    {
        return PlayerModule.All.FirstOrDefault( p =>
            p.PlayerName != null &&
            p.PlayerName.Contains( nameFragment, System.StringComparison.OrdinalIgnoreCase ) );
    }
}
