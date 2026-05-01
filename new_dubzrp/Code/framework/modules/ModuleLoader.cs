namespace NewRP.Framework.Modules;

public static class ModuleLoader
{
    public static void Load()
    {
        // Core modules
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Player.PlayerModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Damage.DamageModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Respawn.RespawnModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Jobs.JobModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Economy.EconomyModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Interaction.InteractionModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Spawn.SpawnModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Doors.DoorsModule() );

        // New systems
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Notifications.NotificationsModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Chat.ChatModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Admin.AdminModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.Market.MarketModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.SpawnMenu.SpawnMenuModule() );
        ModuleManager.RegisterFactory( () => new NewRP.Modules.JobVote.JobVoteModule() );
    }
}
