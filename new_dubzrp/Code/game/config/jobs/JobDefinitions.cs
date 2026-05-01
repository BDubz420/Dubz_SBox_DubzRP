using NewRP.Modules.Jobs;

namespace NewRP.Game.Config;

public static class JobDefinitions
{
    public static void RegisterAll()
    {
        // Default / Civilian
        JobRegistry.Register( new Job( "citizen", "Citizen", "citizen", 50, "#3B82F6" ) );

        // Crime
        JobRegistry.Register( new Job( "thief", "Thief", "thief", 25, "#EF4444", maxPlayers: 4 ) );
        JobRegistry.Register( new Job( "gangster", "Gangster", "gangster", 30, "#DC2626", maxPlayers: 4 ) );
        JobRegistry.Register( new Job( "mob_boss", "Mob Boss", "mob_boss", 75, "#991B1B", maxPlayers: 1, requiresVote: true ) );
        JobRegistry.Register( new Job( "hitman", "Hitman", "hitman", 0, "#7F1D1D", maxPlayers: 2 ) );

        // Law Enforcement
        JobRegistry.Register( new Job( "police", "Police Officer", "police", 65, "#2563EB", maxPlayers: 4 ) );
        JobRegistry.Register( new Job( "police_chief", "Police Chief", "police_chief", 85, "#1D4ED8", maxPlayers: 1, requiresVote: true ) );
        JobRegistry.Register( new Job( "swat", "SWAT", "swat", 75, "#1E40AF", maxPlayers: 3 ) );
        JobRegistry.Register( new Job( "swat_leader", "SWAT Leader", "swat_leader", 90, "#1E3A8A", maxPlayers: 1 ) );

        // Government
        JobRegistry.Register( new Job( "mayor", "Mayor", "mayor", 100, "#7C3AED", maxPlayers: 1, requiresVote: true ) );
        JobRegistry.Register( new Job( "secret_service", "Secret Service", "secret_service", 70, "#6D28D9", maxPlayers: 2 ) );

        // Services
        JobRegistry.Register( new Job( "medic", "Medic", "medic", 55, "#10B981", maxPlayers: 3 ) );
        JobRegistry.Register( new Job( "gun_dealer", "Gun Dealer", "gun_dealer", 45, "#F59E0B", maxPlayers: 2 ) );
        JobRegistry.Register( new Job( "cook", "Cook", "cook", 40, "#F97316", maxPlayers: 2 ) );

        // Admin
        JobRegistry.Register( new Job( "admin_on_duty", "Admin on Duty", "admin", 0, "#F43F5E", adminOnly: true ) );
    }
}
