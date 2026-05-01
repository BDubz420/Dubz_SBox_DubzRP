using NewRP.Framework.Entities;
using NewRP.Modules.Interaction;
using NewRP.Modules.Player;

namespace NewRP.Modules.Doors;

public sealed class DoorInteractable : GameComponent, IInteractable
{
    public bool CanInteract(PlayerComponent player)
    {
        var ownership = GameObject.Components.Get<DoorOwnershipComponent>();

        if (ownership != null && ownership.IsLocked)
        {
            if (!ownership.CanAccess(player))
                return false;
        }

        return true;
    }

    public string GetInteractionText(PlayerComponent player)
    {
        var ownership = GameObject.Components.Get<DoorOwnershipComponent>();

        if (ownership != null && ownership.IsLocked && !ownership.CanAccess(player))
            return "Locked";

        return "Use Door";
    }

    public void Interact(PlayerComponent player)
    {
        var door = GameObject.Components.Get<DoorComponent>();
        var ownership = GameObject.Components.Get<DoorOwnershipComponent>();

        if (door == null)
            return;

        if (ownership != null && ownership.IsLocked)
        {
            if (!ownership.CanAccess(player))
                return;
        }

        door.Toggle(player);
    }
}