using NewRP.Framework.Core;
using NewRP.Framework.Modules;

namespace NewRP.Modules.SpawnMenu;

public sealed class SpawnMenuModule : GameModule
{
    protected override void Initialize()
    {
        SpawnMenuRegistry.Clear();
        RegisterDefaults();
        ToolRegistry.Clear();
        RegisterDefaultTools();
        BootLog.Module( Id, "Spawn menu system ready" );
    }

    private static void RegisterDefaults()
    {
        SpawnMenuRegistry.RegisterCategory( "Props", new[]
        {
            new SpawnableItem( "wooden_crate", "Wooden Crate", "models/citizen_props/crate01.vmdl", "Props" ),
            new SpawnableItem( "wooden_barrel", "Barrel", "models/citizen_props/barrel01.vmdl", "Props" ),
            new SpawnableItem( "chair", "Chair", "models/citizen_props/chair01.vmdl", "Props" ),
            new SpawnableItem( "table", "Table", "models/citizen_props/table_rectangular01.vmdl", "Props" ),
            new SpawnableItem( "couch", "Couch", "models/citizen_props/couch01.vmdl", "Props" ),
            new SpawnableItem( "bench", "Bench", "models/citizen_props/bench01.vmdl", "Props" ),
            new SpawnableItem( "trashcan", "Trash Can", "models/citizen_props/trashcan01.vmdl", "Props" ),
        } );

        SpawnMenuRegistry.RegisterCategory( "Vehicles", new[]
        {
            new SpawnableItem( "car_sedan", "Sedan", "models/vehicles/sedan/sedan.vmdl", "Vehicles" ),
            new SpawnableItem( "car_truck", "Truck", "models/vehicles/truck/truck.vmdl", "Vehicles" ),
        } );

        SpawnMenuRegistry.RegisterCategory( "NPCs", new[]
        {
            new SpawnableItem( "npc_citizen", "Citizen NPC", "models/citizen/citizen.vmdl", "NPCs" ),
        } );

        SpawnMenuRegistry.RegisterCategory( "Entities", new[]
        {
            new SpawnableItem( "money_printer", "Money Printer", "models/citizen_props/newspaper01.vmdl", "Entities" ),
            new SpawnableItem( "shelf_a", "Shelf A", "models/citizen_props/shelf01.vmdl", "Entities" ),
        } );
    }

    private static void RegisterDefaultTools()
    {
        ToolRegistry.Register( new ToolDefinition( "physgun", "Physics Gun", "Grab and move objects with physics" ) );
        ToolRegistry.Register( new ToolDefinition( "toolgun", "Tool Gun", "Multi-purpose tool for world editing" ) );
        ToolRegistry.Register( new ToolDefinition( "remover", "Remover", "Remove spawned props" ) );
        ToolRegistry.Register( new ToolDefinition( "color", "Color Tool", "Change the color of props" ) );
        ToolRegistry.Register( new ToolDefinition( "material", "Material Tool", "Change the material of props" ) );
        ToolRegistry.Register( new ToolDefinition( "rope", "Rope", "Connect two objects with a rope" ) );
        ToolRegistry.Register( new ToolDefinition( "weld", "Weld", "Weld two objects together" ) );
        ToolRegistry.Register( new ToolDefinition( "nocollide", "No Collide", "Disable collision between objects" ) );
    }

    protected override void Shutdown()
    {
        SpawnMenuRegistry.Clear();
        ToolRegistry.Clear();
    }
}
