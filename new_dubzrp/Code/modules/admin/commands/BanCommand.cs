using System;
using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class BanCommand : ChatCommand
{
    public override string Name => "ban";
    public override string Description => "Ban a player from the server";
    public override string Usage => "/ban <player> [duration_minutes] [reason]";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /ban <player> [duration_minutes] [reason]" );
            return;
        }

        var target = FindPlayer( args[0] );
        if ( target == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        var conn = target.Network?.Owner;
        if ( conn == null ) return;

        TimeSpan? duration = null;
        string reason = "Banned by admin";
        int reasonStart = 1;

        if ( args.Length > 1 && int.TryParse( args[1], out int minutes ) && minutes > 0 )
        {
            duration = TimeSpan.FromMinutes( minutes );
            reasonStart = 2;
        }

        if ( args.Length > reasonStart )
            reason = string.Join( " ", args.Skip( reasonStart ) );

        AdminService.Ban( conn.SteamId, reason, duration );

        var durationText = duration.HasValue ? $" for {duration.Value.TotalMinutes} min" : " permanently";
        ChatManager.SendSystemMessage( $"{target.PlayerName} was banned{durationText}: {reason}", "#F87171" );

        AdminService.KickPlayer( target, reason );
    }

    private static PlayerComponent FindPlayer( string nameFragment )
    {
        return PlayerModule.All.FirstOrDefault( p =>
            p.PlayerName != null &&
            p.PlayerName.Contains( nameFragment, StringComparison.OrdinalIgnoreCase ) );
    }
}
