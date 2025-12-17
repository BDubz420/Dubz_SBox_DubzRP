using Sandbox;

/// <summary>
/// Add this to a GameObject in your scene (not on the player).
/// It will create the HUD for the local player.
/// </summary>
public sealed class HudManager : Component
{
	protected override void OnAwake()
	{
		base.OnAwake();

		// Create the HUD once at scene start
		if ( Components.Get<PlayerHUD>() == null )
		{
			var hud = Components.Create<PlayerHUD>();
			Log.Info( "HudManager: Created PlayerHUD" );
		}
	}

	protected override void OnUpdate()
	{
		// Find local player
		var localPlayer = Scene.GetAllComponents<Player>()
			.FirstOrDefault( p =>
			{
				var owner = p.GameObject?.Network?.Owner;
				return owner == null || owner == Connection.Local;
			} );

		// Store reference for HUD to use
		if ( localPlayer != null )
		{
			var hud = Components.Get<PlayerHUD>();
			if ( hud != null )
			{
				// HUD will find player through GameObject instead
			}
		}
	}
}
