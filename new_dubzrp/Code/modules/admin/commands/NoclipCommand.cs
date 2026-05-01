using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class NoclipCommand : ChatCommand
{
    public override string Name => "noclip";
    public override string Description => "Toggle noclip for yourself or a player";
    public override string Usage => "/noclip [player]";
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

        var noclip = target.GameObject.Components.Get<NoclipController>();
        bool enabling = noclip == null || !noclip.Enabled;

        AdminService.SetNoclip( target, enabling );
        NotificationManager.Info( $"Noclip {(enabling ? "enabled" : "disabled")} for {target.PlayerName}" );
    }
}
