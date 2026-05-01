using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.JobVote;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Chat.Commands;

public sealed class VoteCommand : ChatCommand
{
    public override string Name => "vote";
    public override string Description => "Vote yes or no on the current vote";
    public override string Usage => "/vote <yes|no>";

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            NotificationManager.Error( "Usage: /vote <yes|no>" );
            return;
        }

        var input = args[0].ToLowerInvariant();
        bool? yes = input switch
        {
            "yes" or "y" or "1" => true,
            "no" or "n" or "0" => false,
            _ => null
        };

        if ( !yes.HasValue )
        {
            NotificationManager.Error( "Usage: /vote <yes|no>" );
            return;
        }

        JobVoteManager.CastVote( caller, yes.Value );
    }
}
