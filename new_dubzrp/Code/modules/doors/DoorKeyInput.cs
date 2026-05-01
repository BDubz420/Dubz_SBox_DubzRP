using Sandbox;
using System.Linq;
using NewRP.Modules.Player;

namespace NewRP.Modules.Doors;

public sealed class DoorKeyInput : Component
{
    protected override void OnUpdate()
    {
        if ( !Input.Pressed( "reload" ) )
            return;

        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault( x => x.GameObject.Network.Owner == Connection.Local );

        if ( player == null )
            return;

        if ( !HasKeys( player ) )
            return;

        var cam = Scene.Camera;
        if ( cam == null )
            return;

        var trace = Scene.Trace
            .Ray(
                cam.WorldPosition,
                cam.WorldPosition + cam.WorldRotation.Forward * 200f
            )
            .IgnoreGameObject( player.GameObject )
            .Run();

        if ( !trace.Hit ) return;

        var door = trace.GameObject.Components.Get<DoorComponent>();
        var ownership = trace.GameObject.Components.Get<DoorOwnershipComponent>();

        if ( door == null || ownership == null )
            return;

        ownership.ToggleLock( player );
    }

    private bool HasKeys( PlayerComponent player )
    {
        var inv = player.Inventory;
        if ( inv == null ) return false;

        var slot = inv.Slots[inv.ActiveIndex];
        if ( slot == null || !slot.HasWeapon ) return false;

        return slot.Weapon == "Keys";
    }
}