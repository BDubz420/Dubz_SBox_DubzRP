using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Chat.Commands;

public sealed class DropMoneyCommand : ChatCommand
{
    public override string Name => "dropmoney";
    public override string Description => "Drop money on the ground";
    public override string Usage => "/dropmoney <amount>";

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( caller?.Data == null )
            return;

        if ( args.Length == 0 || !int.TryParse( args[0], out int amount ) || amount <= 0 )
        {
            NotificationManager.Error( "Usage: /dropmoney <amount>" );
            return;
        }

        if ( !caller.Data.TakeMoney( amount ) )
        {
            NotificationManager.Error( "You don't have enough money." );
            return;
        }

        NotificationManager.Success( $"Dropped ${amount}" );
    }
}
