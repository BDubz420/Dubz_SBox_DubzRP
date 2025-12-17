using Sandbox;
using System;

/// <summary>
/// PistolWeapon component for semi-automatic pistols. Works with InteractableEntity tag system.
/// Add this component alongside InteractableEntity with the "weapon" and "pistol" tags.
/// </summary>
public class PistolWeapon : Component
{
    [Property] public string PistolName { get; set; } = "9mm Pistol";
    
    [Property] public int MagazineSize { get; set; } = 15;
    [Property] public int CurrentAmmo { get; set; } = 15;
    [Property] public int ReserveAmmo { get; set; } = 45;
    
    [Property] public float FireRate { get; set; } = 0.15f; // Time between shots in seconds
    [Property] public float Damage { get; set; } = 20f;
    [Property] public float Range { get; set; } = 3000f;
    [Property] public float ReloadTime { get; set; } = 2f;
    [Property] public float Recoil { get; set; } = 2f; // Recoil amount
    
    [Property] public GameObject MuzzleFlashEffect { get; set; }
    [Property] public SoundEvent FireSound { get; set; }
    [Property] public SoundEvent ReloadSound { get; set; }
    [Property] public SoundEvent EmptySound { get; set; }

    private float lastFireTime = 0f;
    private bool isReloading = false;
    private float reloadStartTime = 0f;

    protected override void OnStart()
    {
        base.OnStart();
        Log.Info( $"PistolWeapon initialized: {PistolName}" );
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();

        // Handle reload progress
        if ( isReloading )
        {
            if ( Time.Now - reloadStartTime >= ReloadTime )
            {
                FinishReload();
            }
        }
    }

    /// <summary>
    /// Fire the pistol (semi-automatic - one shot per trigger pull)
    /// </summary>
    public bool Fire()
    {
        if ( isReloading )
        {
            Log.Info( "Cannot fire while reloading" );
            return false;
        }

        if ( CurrentAmmo <= 0 )
        {
            PlayEmptySound();
            Log.Info( "Out of ammo! Reload required." );
            // Auto-reload if we have reserve ammo
            if ( ReserveAmmo > 0 )
            {
                Reload();
            }
            return false;
        }

        // Check fire rate (prevent spam clicking faster than fire rate)
        if ( Time.Now - lastFireTime < FireRate )
        {
            return false;
        }

        lastFireTime = Time.Now;
        CurrentAmmo--;

        // Perform raycast from camera center
        var camera = Scene.Camera;
        if ( camera != null )
        {
            var ray = camera.ScreenPixelToRay( Screen.Size / 2 );
            
            // Add slight random spread for realism (pistols aren't perfectly accurate)
            var spread = Game.Random.Float( -0.01f, 0.01f ) * Recoil;
            var spreadX = Game.Random.Float( -0.01f, 0.01f ) * Recoil;
            ray.Forward += new Vector3( spread, spreadX, 0 );
            ray.Forward = ray.Forward.Normal;

            var trace = Scene.Trace.Ray( ray, Range )
                .IgnoreGameObject( GameObject.Root ) // Ignore the player
                .WithoutTags( "trigger" )
                .Run();

            if ( trace.Hit )
            {
                // Hit something!
                Log.Info( $"Hit {trace.GameObject?.Name} at distance {trace.Distance}" );

                // Apply damage if hit a player
                var hitPlayer = trace.GameObject?.Components.Get<Player>();
                if ( hitPlayer != null )
                {
                    hitPlayer.TakeDamage( (int)Damage );
                    Log.Info( $"Dealt {Damage} damage to player" );
                }

                // Create bullet impact effect at hit position
                CreateImpactEffect( trace.HitPosition, trace.Normal );
            }
        }

        // Play effects
        PlayFireSound();
        PlayMuzzleFlash();

        Log.Info( $"Fired {PistolName}! Ammo: {CurrentAmmo}/{MagazineSize}" );
        return true;
    }

    /// <summary>
    /// Start reloading the pistol
    /// </summary>
    public void Reload()
    {
        if ( isReloading )
        {
            Log.Info( "Already reloading" );
            return;
        }

        if ( CurrentAmmo >= MagazineSize )
        {
            Log.Info( "Magazine is full" );
            return;
        }

        if ( ReserveAmmo <= 0 )
        {
            Log.Info( "No reserve ammo" );
            return;
        }

        isReloading = true;
        reloadStartTime = Time.Now;
        PlayReloadSound();

        Log.Info( $"Reloading {PistolName}..." );
    }

    /// <summary>
    /// Complete the reload
    /// </summary>
    private void FinishReload()
    {
        int ammoNeeded = MagazineSize - CurrentAmmo;
        int ammoToReload = Math.Min( ammoNeeded, ReserveAmmo );

        CurrentAmmo += ammoToReload;
        ReserveAmmo -= ammoToReload;

        isReloading = false;

        Log.Info( $"Reload complete! Ammo: {CurrentAmmo}/{MagazineSize}, Reserve: {ReserveAmmo}" );
    }

    /// <summary>
    /// Add ammo to reserves
    /// </summary>
    public void AddAmmo( int amount )
    {
        ReserveAmmo += amount;
        Log.Info( $"Added {amount} ammo. Reserve: {ReserveAmmo}" );
    }

    /// <summary>
    /// Check if currently reloading
    /// </summary>
    public bool IsReloading => isReloading;

    /// <summary>
    /// Get reload progress (0 to 1)
    /// </summary>
    public float GetReloadProgress()
    {
        if ( !isReloading ) return 0f;
        return ( (Time.Now - reloadStartTime) / ReloadTime ).Clamp( 0f, 1f );
    }

    private void PlayFireSound()
    {
        if ( FireSound != null )
        {
            Sound.Play( FireSound, WorldPosition );
        }
    }

    private void PlayReloadSound()
    {
        if ( ReloadSound != null )
        {
            Sound.Play( ReloadSound, WorldPosition );
        }
    }

    private void PlayEmptySound()
    {
        if ( EmptySound != null )
        {
            Sound.Play( EmptySound, WorldPosition );
        }
    }

    private void PlayMuzzleFlash()
    {
        if ( MuzzleFlashEffect != null && MuzzleFlashEffect.IsValid )
        {
            // TODO: Trigger particle effect or flash animation
            Log.Info( "Muzzle flash!" );
        }
    }

    private void CreateImpactEffect( Vector3 position, Vector3 normal )
    {
        // TODO: Spawn bullet impact particle effect
        // For now, just log
        Log.Info( $"Bullet impact at {position}" );
        
        // You can spawn a particle effect here:
        // var impact = Scene.CreateObject();
        // impact.WorldPosition = position;
        // var particles = impact.Components.Create<ParticleEffect>();
        // particles.ParticleSystem = ParticleSystem.Load( "particles/impact_concrete.vpcf" );
    }

    /// <summary>
    /// Get current ammo display string
    /// </summary>
    public string GetAmmoDisplay()
    {
        return $"{CurrentAmmo}/{ReserveAmmo}";
    }
}
