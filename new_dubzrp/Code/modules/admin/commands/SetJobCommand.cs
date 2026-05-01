using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;
using NewRP.Modules.Jobs;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Admin.Commands;

public sealed class SetJobCommand : ChatCommand
{
    public override string Name => "setjob";
    public override string Description => "Set a player's job";
    public override string Usage => "/setjob <player> <job_id>";
    public override bool AdminOnly => true;

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length < 2 )
        {
            NotificationManager.Error( "Usage: /setjob <player> <job_id>" );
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

        var job = JobRegistry.Get( args[1].ToLowerInvariant() );
        if ( job == null )
        {
            NotificationManager.Error( $"Job '{args[1]}' not found." );
            return;
        }

        target.Data.RequestSetJob( job );
        NotificationManager.Success( $"Set {target.PlayerName}'s job to {job.Name}" );
    }
}
