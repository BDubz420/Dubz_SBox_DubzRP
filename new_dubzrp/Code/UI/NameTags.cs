using Sandbox;

/// <summary>
/// Simple nametag component that displays on a TextRenderer.
/// Attach to a world UI text element in your player prefab.
/// </summary>
public sealed class NameTag : Component
{
	[Property]
	public TextRenderer TextDisplay { get; set; }

	private GameObject targetObject;

	protected override void OnStart()
	{
		targetObject = GameObject.Parent;
		UpdateName();
	}

	private void UpdateName()
	{
		if ( TextDisplay == null ) return;

		if ( targetObject != null )
		{
			var name = targetObject.Name ?? "Player";
			// Remove "player -" prefix if it exists
			if ( name.StartsWith( "player -", System.StringComparison.OrdinalIgnoreCase ) )
			{
				name = name.Substring( 8 ).Trim();
			}
			TextDisplay.Text = name;
		}
	}

	protected override void OnUpdate()
	{
		if ( TextDisplay == null || targetObject == null )
			return;

		// Face camera (billboard effect)
		var camera = Game.ActiveScene?.Camera;
		if ( camera != null )
		{
#pragma warning disable CS0618
			var camPos = camera.Transform.Position;
			var myPos = Transform.Position;
#pragma warning restore CS0618
			var direction = (camPos - myPos).Normal;
			var rotation = Rotation.LookAt( direction, Vector3.Up );
			// Rotate 180 degrees to face the player
			WorldRotation = rotation * Rotation.FromYaw( 180 );
		}
	}
}
