using NewRP.Framework.Core;
using NewRP.Framework.Modules;
using NewRP.Modules.Chat;
using NewRP.Modules.Chat.Commands;

namespace NewRP.Modules.JobVote;

public sealed class JobVoteModule : GameModule
{
    protected override void Initialize()
    {
        JobVoteManager.Clear();
        ChatManager.RegisterCommand( new VoteCommand() );
        BootLog.Module( Id, "Job vote system ready" );
    }

    protected override void Shutdown()
    {
        JobVoteManager.Clear();
    }
}
