using NewRP.Modules.Player;

namespace NewRP.Modules.Doors;

public sealed class DoorOpenedEvent
{
    public DoorComponent Door { get; }
    public PlayerComponent Player { get; }

    public DoorOpenedEvent( DoorComponent door, PlayerComponent player )
    {
        Door = door;
        Player = player;
    }
}

public sealed class DoorClosedEvent
{
    public DoorComponent Door { get; }
    public PlayerComponent Player { get; }

    public DoorClosedEvent( DoorComponent door, PlayerComponent player )
    {
        Door = door;
        Player = player;
    }
}

public sealed class DoorLockedEvent
{
    public DoorComponent Door { get; }
    public PlayerComponent Player { get; }

    public DoorLockedEvent( DoorComponent door, PlayerComponent player )
    {
        Door = door;
        Player = player;
    }
}

public sealed class DoorUnlockedEvent
{
    public DoorComponent Door { get; }
    public PlayerComponent Player { get; }

    public DoorUnlockedEvent( DoorComponent door, PlayerComponent player )
    {
        Door = door;
        Player = player;
    }
}
