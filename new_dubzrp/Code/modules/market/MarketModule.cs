using NewRP.Framework.Core;
using NewRP.Framework.Modules;

namespace NewRP.Modules.Market;

public sealed class MarketModule : GameModule
{
    protected override void Initialize()
    {
        MarketRegistry.Clear();
        RegisterDefaultItems();
        BootLog.Module( Id, "Market system ready" );
    }

    private static void RegisterDefaultItems()
    {
        MarketRegistry.Register( new MarketItem(
            "lockpick", "Lockpick", "Used to pick locked doors", "Tools", 250
        ) );

        MarketRegistry.Register( new MarketItem(
            "keypad_cracker", "Keypad Cracker", "Cracks door keypads", "Tools", 500
        ) );

        MarketRegistry.Register( new MarketItem(
            "medkit", "Medkit", "Heals 50 HP", "Health", 100
        ) );

        MarketRegistry.Register( new MarketItem(
            "armor_vest", "Armor Vest", "Grants 50 armor", "Health", 200
        ) );

        MarketRegistry.Register( new MarketItem(
            "pistol", "Pistol", "A standard 9mm pistol", "Weapons", 500
        ) );

        MarketRegistry.Register( new MarketItem(
            "smg", "SMG", "A compact submachine gun", "Weapons", 1200
        ) );

        MarketRegistry.Register( new MarketItem(
            "shotgun", "Shotgun", "A pump-action shotgun", "Weapons", 1500
        ) );

        MarketRegistry.Register( new MarketItem(
            "ammo_pistol", "Pistol Ammo", "A box of 9mm rounds", "Ammo", 75
        ) );

        MarketRegistry.Register( new MarketItem(
            "ammo_smg", "SMG Ammo", "A box of SMG rounds", "Ammo", 100
        ) );

        MarketRegistry.Register( new MarketItem(
            "ammo_shotgun", "Shotgun Shells", "A box of 12-gauge shells", "Ammo", 120
        ) );

        MarketRegistry.Register( new MarketItem(
            "money_printer", "Money Printer", "Prints money over time (illegal)", "Contraband", 2000
        ) );

        MarketRegistry.Register( new MarketItem(
            "drug_lab", "Drug Lab", "Produces drugs for sale (illegal)", "Contraband", 3000
        ) );

        MarketRegistry.Register( new MarketItem(
            "food_pizza", "Pizza", "Restores hunger", "Food", 25
        ) );

        MarketRegistry.Register( new MarketItem(
            "food_water", "Water Bottle", "Restores thirst", "Food", 15
        ) );
    }

    protected override void Shutdown()
    {
        MarketRegistry.Clear();
    }
}
