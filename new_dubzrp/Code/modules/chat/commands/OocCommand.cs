using NewRP.Modules.Player;

namespace NewRP.Modules.Chat.Commands;

public sealed class OocCommand : ChatCommand
{
    public override string Name => "ooc";
    public override string Description => "Send an out-of-character message";
    public override string Usage => "/ooc <message>";

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            ChatManager.SendSystemMessage( "Usage: /ooc <message>", "#F87171" );
            return;
        }

        var name = caller?.Network?.Owner?.DisplayName ?? caller?.PlayerName ?? "Player";
        var text = string.Join( " ", args );

        ChatManager.SendSystemMessage( $"[OOC] {name}: {text}", "#94A3B8" );
    }
}
