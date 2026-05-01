using NewRP.Framework.Core;
using NewRP.Framework.Modules;
using NewRP.Modules.Chat;
using NewRP.Modules.Admin.Commands;

namespace NewRP.Modules.Admin;

public sealed class AdminModule : GameModule
{
    protected override void Initialize()
    {
        AdminService.Load();
        RegisterAdminCommands();
        BootLog.Module( Id, "Admin system ready" );
    }

    private static void RegisterAdminCommands()
    {
        ChatManager.RegisterCommand( new KickCommand() );
        ChatManager.RegisterCommand( new BanCommand() );
        ChatManager.RegisterCommand( new UnbanCommand() );
        ChatManager.RegisterCommand( new NoclipCommand() );
        ChatManager.RegisterCommand( new GodCommand() );
        ChatManager.RegisterCommand( new GiveMoneyCommand() );
        ChatManager.RegisterCommand( new SetJobCommand() );
        ChatManager.RegisterCommand( new TeleportCommand() );
        ChatManager.RegisterCommand( new BringCommand() );
        ChatManager.RegisterCommand( new GotoCommand() );
    }

    protected override void Shutdown()
    {
        AdminService.Save();
    }
}
