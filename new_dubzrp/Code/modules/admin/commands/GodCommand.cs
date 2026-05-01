using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class GodCommand : ChatCommand
{
    public override string Name => "god";
    public override string Description => "Toggle god mode for yourself or a player";
    public override string Usage => "/god [player]";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        PlayerComponent target = caller;

        if ( args.Length > 0 )
        {
            target = PlayerModule.All.FirstOrDefault( p =>
                p.PlayerName != null &&
                p.PlayerName.Contains( args[0], System.StringComparison.OrdinalIgnoreCase ) );

            if ( target == null )
            {
                NotificationManager.Error( $"Player '{args[0]}' not found." );
                return;
            }
        }

        if ( target?.Data == null ) return;

        bool enabling = !target.Data.IsGodMode;
        AdminService.GodMode( target, enabling );
        NotificationManager.Info( $"God mode {(enabling ? "enabled" : "disabled")} for {target.PlayerName}" );
    }
}
