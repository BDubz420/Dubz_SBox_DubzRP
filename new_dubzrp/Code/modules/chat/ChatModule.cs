using NewRP.Framework.Core;
using NewRP.Framework.Modules;
using NewRP.Modules.Chat.Commands;

namespace NewRP.Modules.Chat;

public sealed class ChatModule : GameModule
{
    protected override void Initialize()
    {
        ChatManager.Clear();
        RegisterBuiltinCommands();
        BootLog.Module( Id, "Chat system ready" );
    }

    private static void RegisterBuiltinCommands()
    {
        ChatManager.RegisterCommand( new HelpCommand() );
        ChatManager.RegisterCommand( new MeCommand() );
        ChatManager.RegisterCommand( new RollCommand() );
        ChatManager.RegisterCommand( new OocCommand() );
        ChatManager.RegisterCommand( new DropMoneyCommand() );
    }

    protected override void Shutdown()
    {
        ChatManager.Clear();
    }
}
