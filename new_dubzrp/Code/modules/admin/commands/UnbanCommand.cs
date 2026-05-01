using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class UnbanCommand : ChatCommand
{
    public override string Name => "unban";
    public override string Description => "Unban a player by SteamID";
    public override string Usage => "/unban <steamid>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 || !long.TryParse( args[0], out long steamId ) )
        {
            NotificationManager.Error( "Usage: /unban <steamid>" );
            return;
        }

        AdminService.Unban( steamId );
        NotificationManager.Success( $"Unbanned SteamID {steamId}" );
    }
}
