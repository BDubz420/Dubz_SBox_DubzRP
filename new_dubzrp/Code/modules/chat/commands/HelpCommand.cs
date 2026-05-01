using NewRP.Modules.Player;

namespace NewRP.Modules.Chat.Commands;

public sealed class HelpCommand : ChatCommand
{
    public override string Name => "help";
    public override string Description => "Show available commands";

    public override void Execute( PlayerComponent caller, string[] args )
    {
        ChatManager.SendSystemMessage( "--- Available Commands ---" );

        foreach ( var cmd in ChatManager.Commands.Values )
        {
            ChatManager.SendSystemMessage( $"  {cmd.Usage} - {cmd.Description}", "#6CB6FF" );
        }
    }
}
