using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class GiveMoneyCommand : ChatCommand
{
    public override string Name => "givemoney";
    public override string Description => "Give money to a player";
    public override string Usage => "/givemoney <player> <amount>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length < 2 )
        {
            NotificationManager.Error( "Usage: /givemoney <player> <amount>" );
            return;
        }

        var target = PlayerModule.All.FirstOrDefault( p =>
            p.PlayerName != null &&
            p.PlayerName.Contains( args[0], System.StringComparison.OrdinalIgnoreCase ) );

        if ( target?.Data == null )
        {
            NotificationManager.Error( $"Player '{args[0]}' not found." );
            return;
        }

        if ( !int.TryParse( args[1], out int amount ) || amount <= 0 )
        {
            NotificationManager.Error( "Amount must be a positive number." );
            return;
        }

        target.Data.AddMoney( amount );
        NotificationManager.Success( $"Gave ${amount} to {target.PlayerName}" );
        ChatManager.SendSystemMessage( $"{target.PlayerName} received ${amount} from an admin", "#4ADE80" );
    }
}
