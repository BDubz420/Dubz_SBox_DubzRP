using Sandbox;

/// <summary>
/// PlayerMain aggregates core player subsystems and ensures the HUD is created for the local owner.
/// Add only this component to your player prefab; it will create/attach the rest if missing.
/// </summary>
public sealed class PlayerMain : Component
{
    [Property] public bool AutoCreateHUD { get; set; } = true;

    protected override void OnStart()
    {
        // Ensure required gameplay subsystems exist
        EnsureComponent<Player>();
        EnsureComponent<Wallet>();
        EnsureComponent<PlayerInventory>();

        if ( AutoCreateHUD )
        {
            // Only the local owner should create the HUD
            var owner = GameObject?.Network?.Owner;
            var isLocal = owner == null || owner == Connection.Local;
            if ( isLocal )
            {
                // Find or create HUD GameObject in scene
                var hudGO = Scene.GetAllObjects( false ).FirstOrDefault( go => go.Name == "PlayerHUD" );
                if ( hudGO == null )
                {
                    hudGO = Scene.CreateObject();
                    hudGO.Name = "PlayerHUD";
                    hudGO.Flags = GameObjectFlags.NotNetworked;
                    
                    // Add ScreenPanel and UI components
                    hudGO.Components.Create<ScreenPanel>();
                    hudGO.Components.Create<PlayerHUD>();
                    hudGO.Components.Create<ShelfUI>();
                    
                    Log.Info( "PlayerMain: Created HUD GameObject with ScreenPanel, PlayerHUD, and ShelfUI" );
                }
            }
        }
    }

    protected override void OnUpdate()
    {
    }

    private T EnsureComponent<T>() where T : Component, new()
    {
        var c = Components.Get<T>();
        if ( c == null ) c = Components.Create<T>();
        return c;
    }
}
