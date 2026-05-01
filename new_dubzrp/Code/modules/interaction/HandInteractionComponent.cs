using Sandbox;
using System.Linq;
using NewRP.Modules.Player;


namespace NewRP.Modules.Interaction;

public sealed class HandInteractionComponent : Component
{
    private GameObject _heldObject;
    private Vector3 _holdOffset;
    private float _holdDistance = 100f;

    private bool _rotating;
    private Angles _rotationOffset;

    protected override void OnUpdate()
    {
        if (IsProxy)
            return;

        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault(p => p.GameObject.Network.Owner == Connection.Local);

        if (player == null)
            return;

        var cam = Scene.Camera;
        if (cam == null)
            return;

        var eyePos = cam.WorldPosition;
        var forward = cam.WorldRotation.Forward;

        if (_heldObject == null)
        {
            if (Input.Pressed("attack1"))
            {
                var trace = Scene.Trace
                    .Ray(eyePos, eyePos + forward * 200f)
                    .WithoutTags("player")
                    .Run();

                if (trace.Hit && trace.GameObject != null)
                {
                    var body = trace.GameObject.Components.Get<Rigidbody>();

                    if (body == null)
                    {
                        body = trace.GameObject.Components.GetOrCreate<Rigidbody>();
                    }

                    if (body != null)
                    {
                        _heldObject = trace.GameObject;

                        _holdDistance = trace.Distance;

                        _holdOffset = trace.HitPosition - _heldObject.WorldPosition;

                        _rotationOffset = (_heldObject.WorldRotation - cam.WorldRotation).Angles();
                    }
                }
            }

            return;
        }

        var heldBody = _heldObject.Components.Get<Rigidbody>();

        if (heldBody == null)
        {
            _heldObject = null;
            return;
        }

        float scroll = Input.MouseWheel.y;
        if (scroll != 0)
        {
            _holdDistance += scroll * 10f;
            _holdDistance = _holdDistance.Clamp(50f, 300f);
        }

        var targetPos = eyePos + forward * _holdDistance;
        var currentPos = _heldObject.WorldPosition + _holdOffset;

        var direction = targetPos - currentPos;

        heldBody.Velocity = direction * 10f;

        if (Input.Down("reload"))
        {
            if (!_rotating)
            {
                _rotating = true;
            }

            var delta = Input.AnalogLook;

            var rot = _heldObject.WorldRotation;
            rot *= Rotation.From(new Angles(delta.pitch * -0.2f, delta.yaw * -0.2f, 0));

            _heldObject.WorldRotation = rot;
        }
        else
        {
            _rotating = false;
        }

        if (Input.Pressed("attack2"))
        {
            heldBody.Velocity += forward * 300f;
            _heldObject = null;
            return;
        }

        if (Input.Released("attack1"))
        {
            _heldObject = null;
        }
    }
}