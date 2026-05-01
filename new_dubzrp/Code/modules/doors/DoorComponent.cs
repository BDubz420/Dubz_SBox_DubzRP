using Sandbox;
using NewRP.Framework.Entities;
using NewRP.Modules.Player;

namespace NewRP.Modules.Doors;

public sealed class DoorComponent : GameComponent
{
    public enum DoorOpenMode
    {
        Both,
        ForwardOnly,
        BackwardOnly
    }

    [Property] public float OpenAngle { get; set; } = 90f;
    [Property] public float Speed { get; set; } = 8f;
    [Property] public DoorOpenMode OpenMode { get; set; } = DoorOpenMode.Both;

    private Rotation _closed;
    private Rotation _target;

    public bool IsOpen { get; private set; }

    protected override void OnStart()
    {
        _closed = GameObject.LocalRotation;
        _target = _closed;
    }

    protected override void OnUpdate()
    {
        GameObject.LocalRotation = Rotation.Slerp(
            GameObject.LocalRotation,
            _target,
            Time.Delta * Speed
        );
    }

    public void Toggle( PlayerComponent player )
    {
        if ( IsOpen ) Close();
        else Open( player );
    }

    public void Open( PlayerComponent player )
    {
        float dir = GetDirection( player );
        _target = _closed * Rotation.FromYaw( OpenAngle * dir );
        IsOpen = true;
    }

    public void Close()
    {
        _target = _closed;
        IsOpen = false;
    }

    private float GetDirection( PlayerComponent player )
    {
        if ( OpenMode == DoorOpenMode.ForwardOnly ) return 1f;
        if ( OpenMode == DoorOpenMode.BackwardOnly ) return -1f;

        if ( player == null ) return 1f;

        Vector3 toPlayer = (player.GameObject.WorldPosition - GameObject.WorldPosition).Normal;
        float dot = Vector3.Dot( GameObject.WorldRotation.Forward, toPlayer );

        return dot > 0 ? -1f : 1f;
    }
}