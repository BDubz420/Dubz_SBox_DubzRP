using Sandbox;
using System;

/// <summary>
/// Dice: A rollable dice that displays the result using a TextRenderer.
/// Press E to roll - it will rotate to show the correct face.
/// </summary>
public class DiceCombined : Component
{
	[Property, Title( "Text Display" )]
	public TextRenderer TextDisplay { get; set; }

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
			interactable.CanPickup = true;
			interactable.CanGrabWithHands = true;
			interactable.EntityTags = new System.Collections.Generic.List<string> { "dice", "useable" };
		}

		// Set initial display
		CurrentNumber = Random.Shared.Int( 1, 6 );
		UpdateDisplay();
		SetRotationForNumber( CurrentNumber );

		Log.Info( $"Dice number is: {CurrentNumber}" );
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
	/// Update the text display
	/// </summary>
	private void UpdateDisplay()
	{
		if ( TextDisplay != null )
		{
			TextDisplay.Text = CurrentNumber.ToString();
			TextDisplay.Color = Color.White;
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
	/// Set rotation immediately without animation
	/// </summary>
	private void SetRotationForNumber( int number )
	{
		GameObject.WorldRotation = GetRotationForNumber( number );
	}

	/// <summary>
	/// Get the rotation needed to show a specific dice face on top
	/// Standard dice: opposite faces add up to 7 (1-6, 2-5, 3-4)
	/// </summary>
	private Rotation GetRotationForNumber( int number )
	{
		return number switch
		{
			6 => Rotation.Identity, // 6 on top (default)
			5 => Rotation.FromRoll( -90 ), // Roll left to show 5
			4 => Rotation.FromPitch( 90 ), // Pitch forward to show 4
			3 => Rotation.FromPitch( -90 ), // Pitch backward to show 3
			2 => Rotation.FromRoll( 90 ), // Roll right to show 2
			1 => Rotation.FromPitch( 180 ), // Flip upside down to show 1
			_ => Rotation.Identity
		};
	}

	/// <summary>
	/// Ease out cubic for smooth animation
	/// </summary>
	private float EaseOutCubic( float t )
	{
		return 1f - MathF.Pow( 1f - t, 3f );
	}
}
