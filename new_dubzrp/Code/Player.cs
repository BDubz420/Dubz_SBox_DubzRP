using Sandbox;

/// <summary>
/// Player vitals: health, armor, and fall damage system.
/// </summary>
public class Player : Component
{
	[Sync, Property] public int Health { get; set; } = 100;
	[Property] public int MaxHealth { get; set; } = 100;
	[Sync, Property] public int Armor { get; set; } = 0;
	[Property] public int MaxArmor { get; set; } = 100;
	// Fall damage tuning (gmod-like, but lenient for small drops)
	[Property] public float FallSafeSpeed { get; set; } = 750f;      // no damage below this
	[Property] public float FallHardSpeed { get; set; } = 1100f;     // step-up point for heavier scaling
	[Property] public float FallScaleLight { get; set; } = 0.05f;    // damage per unit between safe and hard
	[Property] public float FallScaleHeavy { get; set; } = 0.12f;    // damage per unit above hard

	private bool wasAirborne = false;
	private float maxFallSpeed = 0f;

	protected override void OnFixedUpdate()
	{
		UpdateFallDamage();
	}

	private void UpdateFallDamage()
	{
		var body = Components.Get<Rigidbody>();
		if ( body == null )
			return;

		// Treat slight upward/ground jitter as grounded
		bool isOnGround = body.Velocity.z >= -50f;

		if ( !isOnGround )
		{
			// Track peak downward speed while airborne
			wasAirborne = true;
			float downSpeed = -body.Velocity.z;
			if ( downSpeed > maxFallSpeed )
				maxFallSpeed = downSpeed;
		}
		else if ( wasAirborne )
		{
			// Landed: apply gmod-style fall damage
			wasAirborne = false;
			float landingSpeed = maxFallSpeed;
			maxFallSpeed = 0f;

			if ( landingSpeed > FallSafeSpeed )
			{
				float damage;
				if ( landingSpeed <= FallHardSpeed )
				{
					// Light scaling for medium falls (e.g., off a car or small roof)
					damage = (landingSpeed - FallSafeSpeed) * FallScaleLight;
				}
				else
				{
					// Carry over light segment, then heavier scaling for big drops
					float lightPortion = (FallHardSpeed - FallSafeSpeed) * FallScaleLight;
					float heavyPortion = (landingSpeed - FallHardSpeed) * FallScaleHeavy;
					damage = lightPortion + heavyPortion;
				}

				int dmg = damage > 0 ? (int)damage : 0;
				if ( dmg > 0 )
					TakeDamage( dmg );
			}
		}
	}

	public void TakeDamage( int damage )
	{
		if ( Armor > 0 )
		{
			int armorAbsorbed = damage < Armor ? damage : Armor;
			Armor -= armorAbsorbed;
			damage -= armorAbsorbed;
		}

		Health -= damage;
		if ( Health < 0 ) Health = 0;
		if ( Health > MaxHealth ) Health = MaxHealth;

		Log.Info( $"Player took {damage} damage. Health: {Health}, Armor: {Armor}" );
	}

	public void Heal( int amount )
	{
		Health += amount;
		if ( Health > MaxHealth ) Health = MaxHealth;
	}

	public void AddArmor( int amount )
	{
		Armor += amount;
		if ( Armor > MaxArmor ) Armor = MaxArmor;
	}
}
