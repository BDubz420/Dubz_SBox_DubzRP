using NewRP.Framework.Core;
using NewRP.Framework.Events;
using NewRP.Framework.Modules;
using NewRP.Modules.Player;
using NewRP.Modules.Player.Events;
using NewRP.Game.Config;

namespace NewRP.Modules.Jobs;

public class JobModule : GameModule
{
    protected override void Initialize()
    {
        JobRegistry.Clear();

        JobDefinitions.RegisterAll();

        EventBus.Subscribe<PlayerSpawnedEvent>(OnPlayerSpawned);

        BootLog.Module(Id, "Job system ready");
    }

    private void OnPlayerSpawned(PlayerSpawnedEvent ev)
    {
        var player = ev.Player;

        if (player?.Data == null)
            return;

        if (player.Data.CurrentJob != null)
            return;

        var job = JobRegistry.Get("citizen");

        if (job == null)
        {
            BootLog.Error("[JobModule] Default job 'citizen' is missing");
            return;
        }

        player.Data.SetJob(job);

        BootLog.Info($"[JobModule] Assigned default job to {player.PlayerName}");
    }

    protected override void Shutdown()
    {
        EventBus.Unsubscribe<PlayerSpawnedEvent>(OnPlayerSpawned);
        JobRegistry.Clear();
    }
}