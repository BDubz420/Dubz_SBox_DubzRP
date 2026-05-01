using System;
using Sandbox;
using NewRP.Framework.Core;
using NewRP.Framework.Modules;
using NewRP.Modules.Player;
using NewRP.Modules.Jobs;
using System.Threading.Tasks;

namespace NewRP.Modules.Spawn;

public class SpawnModule : GameModule
{
    public override Type[] Dependencies => new[]
    {
        typeof(PlayerModule)
    };

    public static void OnPrefabsReady()
    {
        if (!Networking.IsHost)
            return;

        BootLog.Info("[SpawnModule] Prefabs ready");
    }

    private async Task RunSpawn()
    {
        BootLog.Module(Id, "Spawning initial player");

        SpawnInitialPlayer();
    }

    private async void SpawnInitialPlayer()
    {
        var dummy = new PlayerComponent();
        dummy.Data = new PlayerData(dummy);

        var job = JobRegistry.Get("citizen");
        dummy.Data.SetJob(job);

        var go = await SpawnService.SpawnPlayer(dummy);

        if (go == null)
        {
            BootLog.Error("[SpawnModule] Failed to spawn initial player");
            return;
        }

        var player = go.Components.GetOrCreate<PlayerComponent>();
        player.Data = PlayerData.Load(player);

        BootLog.Info("[SpawnModule] Player spawned");
    }
}