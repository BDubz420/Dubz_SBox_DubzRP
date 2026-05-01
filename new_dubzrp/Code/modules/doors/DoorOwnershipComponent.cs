using NewRP.Framework.Entities;
using NewRP.Modules.Player;

namespace NewRP.Modules.Doors;

public sealed class DoorOwnershipComponent : GameComponent
{
    public PlayerComponent Owner { get; private set; }
    public bool IsLocked { get; private set; }

    public bool HasOwner => Owner != null;

    public bool CanAccess( PlayerComponent player )
    {
        if ( !HasOwner ) return true;
        return Owner == player;
    }

    public bool ToggleLock( PlayerComponent player )
    {
        if ( Owner == null )
            Owner = player;

        if ( Owner != player )
            return false;

        IsLocked = !IsLocked;
        return true;
    }
}