using NewRP.Modules.Player;

namespace NewRP.Modules.Chat.Commands;

public sealed class MeCommand : ChatCommand
{
    public override string Name => "me";
    public override string Description => "Perform an action in roleplay";
    public override string Usage => "/me <action>";

    public override void Execute( PlayerComponent caller, string[] args )
    {
        if ( args.Length == 0 )
        {
            ChatManager.SendSystemMessage( "Usage: /me <action>", "#F87171" );
            return;
        }

        var name = caller?.Network?.Owner?.DisplayName ?? caller?.PlayerName ?? "Player";
        var action = string.Join( " ", args );

        ChatManager.SendSystemMessage( $"* {name} {action}", "#C084FC" );
    }
}
