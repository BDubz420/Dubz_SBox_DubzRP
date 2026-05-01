using Sandbox;

namespace NewRP.Modules.Admin;

[Title( "Noclip Controller" ), Icon( "flight" )]
public sealed class NoclipController : Component
{
    [Property] public float Speed { get; set; } = 800f;
    [Property] public float FastMultiplier { get; set; } = 3f;
    [Sync] public bool IsNoclipping { get; set; }

    protected override void OnEnabled()
    {
        IsNoclipping = true;

        var cc = GameObject.Components.Get<CharacterController>();
        if ( cc != null )
            cc.Enabled = false;
    }

    protected override void OnDisabled()
    {
        IsNoclipping = false;

        var cc = GameObject.Components.Get<CharacterController>();
        if ( cc != null )
            cc.Enabled = true;
    }

    protected override void OnUpdate()
    {
        if ( IsProxy ) return;

        var cam = Scene.Camera;
        if ( cam == null ) return;

        var forward = cam.WorldRotation.Forward;
        var right = cam.WorldRotation.Right;

        var velocity = Vector3.Zero;

        if ( Input.Down( "Forward" ) ) velocity += forward;
        if ( Input.Down( "Backward" ) ) velocity -= forward;
        if ( Input.Down( "Left" ) ) velocity -= right;
        if ( Input.Down( "Right" ) ) velocity += right;
        if ( Input.Down( "Jump" ) ) velocity += Vector3.Up;
        if ( Input.Down( "Duck" ) ) velocity -= Vector3.Up;

        if ( velocity.Length > 0 )
            velocity = velocity.Normal;

        float speed = Speed;
        if ( Input.Down( "Run" ) )
            speed *= FastMultiplier;

        GameObject.WorldPosition += velocity * speed * Time.Delta;
    }
}
