using System.Collections.Generic;
using NewRP.Framework.Core;
using NewRP.Framework.Events;
using NewRP.Framework.Modules;
using NewRP.Modules.Player.Events;

namespace NewRP.Modules.Player;

public class PlayerModule : GameModule
{
    private static readonly List<PlayerComponent> Players = new();

    public static IReadOnlyList<PlayerComponent> All => Players;

    protected override void Start()
    {
        BootLog.Module(Id, "Player system started");
    }

    public static void Register(PlayerComponent player)
    {
        if (player == null || Players.Contains(player))
            return;

        Players.Add(player);

        BootLog.Info($"Player registered: {player.GameObject}");

        EventBus.Publish(new PlayerSpawnedEvent(player));
    }
    public static void Unregister(PlayerComponent player)
    {
        if (player == null)
            return;

        if (Players.Remove(player))
        {
            BootLog.Info($"Player unregistered: {player.GameObject}");
        }
    }

    protected override void Initialize()
    {
        BootLog.Module(Id, "Player system ready");
    }

    protected override void Shutdown()
    {
        Players.Clear();
        BootLog.Module(Id, "Player system shutdown");
    }
}