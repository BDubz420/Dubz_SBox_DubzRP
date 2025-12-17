using Sandbox;
using Sandbox.UI;
using System;
using System.Linq;

/// <summary>
/// Dice: A rollable dice that displays the result on a WorldPanel.
/// Press E to roll - it will rotate to show the correct face.
/// </summary>
public class Dice : Component
{
	[Property, Title( "Display Panel" )]
	public GameObject DisplayPanel { get; set; }

	[Property, Title( "Roll Duration" )]
	public float RollDuration { get; set; } = 0.5f;

	[Property]
	public int CurrentNumber { get; private set; } = 1;

	private bool isRolling = false;
	private float rollProgress = 0f;
	private Rotation targetRotation;
	private Rotation startRotation;

	protected override void OnStart()
	{
		base.OnStart();

		// Auto-setup InteractableEntity if it doesn't exist
		var interactable = GameObject.Components.Get<InteractableEntity>();
		if ( interactable == null )
		{
			interactable = GameObject.Components.Create<InteractableEntity>();
			interactable.DisplayName = "Dice";
			interactable.Description = "Press E to roll";
			interactable.CanPickup = false;
			interactable.CanGrabWithHands = false;
			interactable.EntityTags = new System.Collections.Generic.List<string> { "dice", "useable" };
		}

		// Set initial display
		UpdateDisplay();
		SetRotationForNumber( CurrentNumber );

		Log.Info( "Dice initialized" );
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();

		// Animate rolling
		if ( isRolling )
		{
			rollProgress += Time.Delta / RollDuration;

			if ( rollProgress >= 1f )
			{
				// Roll complete
				GameObject.WorldRotation = targetRotation;
				isRolling = false;
				rollProgress = 0f;
				UpdateDisplay();
				Log.Info( $"Dice rolled: {CurrentNumber}" );
			}
			else
			{
				// Smooth rotation lerp
				GameObject.WorldRotation = Rotation.Slerp( startRotation, targetRotation, EaseOutCubic( rollProgress ) );
			}
		}
	}

	/// <summary>
	/// Roll the dice to a random number
	/// </summary>
	public void Roll()
	{
		if ( isRolling )
		{
			Log.Info( "Dice is already rolling!" );
			return;
		}

		// Roll random number 1-6
		CurrentNumber = Random.Shared.Int( 1, 6 );
		
		// Start rotation animation
		startRotation = GameObject.WorldRotation;
		targetRotation = GetRotationForNumber( CurrentNumber );
		isRolling = true;
		rollProgress = 0f;

		Log.Info( $"Rolling dice... Target: {CurrentNumber}" );
	}

	/// <summary>
	/// Get the rotation needed to show a specific dice face on top
	/// Standard dice: opposite faces add up to 7 (1-6, 2-5, 3-4)
	/// Rotations are inverted to show correct face
	/// </summary>
	private Rotation GetRotationForNumber( int number )
	{
		return number switch
		{
			6 => Rotation.Identity, // Face 6 on top (default orientation)
			5 => Rotation.FromRoll( -90 ), // Face 5 on top (rotate right)
			4 => Rotation.FromPitch( 90 ), // Face 4 on top (rotate back)
			3 => Rotation.FromPitch( -90 ), // Face 3 on top (rotate forward)
			2 => Rotation.FromRoll( 90 ), // Face 2 on top (rotate left)
			1 => Rotation.FromPitch( 180 ), // Face 1 on top (upside down)
			_ => Rotation.Identity
		};
	}

	/// <summary>
	/// Set rotation immediately without animation
	/// </summary>
	private void SetRotationForNumber( int number )
	{
		GameObject.WorldRotation = GetRotationForNumber( number );
	}

	/// <summary>
	/// Update the WorldPanel display to show current number
	/// </summary>
	private void UpdateDisplay()
	{
		if ( DisplayPanel == null )
		{
			Log.Warning( "Dice: No DisplayPanel assigned" );
			return;
		}

		// Get the WorldPanel component
		var worldPanel = DisplayPanel.Components.Get<Sandbox.WorldPanel>();
		if ( worldPanel == null )
		{
			Log.Warning( "Dice: DisplayPanel has no WorldPanel component" );
			return;
		}

		// WorldPanel should have a PanelComponent that we can access
		// For now, just log - you'll need to set up the panel content in the editor
		Log.Info( $"Dice number is: {CurrentNumber}" );
	}

	/// <summary>
	/// Easing function for smooth animation
	/// </summary>
	private float EaseOutCubic( float t )
	{
		return 1f - MathF.Pow( 1f - t, 3f );
	}

	/// <summary>
	/// Called by InteractableEntity when player presses E
	/// </summary>
	public class DiceInteractable : InteractableEntity
	{
		public override void OnInteract( PlayerInventory playerInventory )
		{
			var dice = GameObject.Components.Get<Dice>();
			if ( dice != null )
			{
				dice.Roll();
			}
			else
			{
				Log.Warning( "DiceInteractable: No Dice component found!" );
			}
		}
	}
}
