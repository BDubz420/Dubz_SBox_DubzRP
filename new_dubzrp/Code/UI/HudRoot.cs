using Sandbox;
using Sandbox.UI;

/// <summary>
/// Ensures there's a ScreenPanel host and the PlayerHUD attached so UI can render.
/// Add this component to any always-present client-side GameObject in your scene.
/// </summary>
public sealed class HudRoot : Component
{
    protected override void OnAwake()
    {
        base.OnAwake();

        // Ensure a ScreenPanel exists on this object (required to render screen-space UI)
        if ( Components.Get<ScreenPanel>() == null )
        {
            Components.Create<ScreenPanel>();
            Log.Info( "HudRoot: Created ScreenPanel" );
        }

        // Ensure the PlayerHUD is present
        if ( Components.Get<PlayerHUD>() == null )
        {
            Components.Create<PlayerHUD>();
            Log.Info( "HudRoot: Created PlayerHUD" );
        }

        // Ensure the ShelfUI is present
        if ( Components.Get<ShelfUI>() == null )
        {
            var shelfUI = Components.Create<ShelfUI>();
            Log.Info( $"HudRoot: Created ShelfUI - Panel null check: {shelfUI.Panel == null}" );
        }
        else
        {
            Log.Info( "HudRoot: ShelfUI already exists" );
        }
    }
}
