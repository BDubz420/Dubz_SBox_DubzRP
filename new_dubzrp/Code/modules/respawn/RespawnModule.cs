using Sandbox;
using NewRP.Framework.Core;
using NewRP.Framework.Events;
using NewRP.Framework.Modules;
using NewRP.Modules.Player;
using NewRP.Modules.Player.Events;
using System.Threading.Tasks;

namespace NewRP.Modules.Respawn;

public class RespawnModule : GameModule
{
    protected override void Initialize()
    {
        EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
        BootLog.Module(Id, "Respawn system ready");
    }

    private async void OnPlayerDied(PlayerDiedEvent ev)
    {
        if (!Networking.IsHost)
            return;

        var player = ev.Player;

        if (player == null || !player.GameObject.IsValid())
            return;

        BootLog.Info($"[Respawn] {player.PlayerName} died");

        await Task.Delay(3000);

        var oldData = player.Data;
        var jobToApply = oldData.PendingJob ?? oldData.CurrentJob;

        var newGO = await SpawnService.SpawnPlayer(player, jobToApply);

        if (newGO == null)
        {
            BootLog.Error("[Respawn] Failed to spawn player");
            return;
        }

        var newPlayer = newGO.Components.GetOrCreate<PlayerComponent>();

        newPlayer.Data = new PlayerData(newPlayer);
        newPlayer.Data.SetJob(jobToApply);
        newPlayer.Data.ClearPendingJob();
        newPlayer.Data.SetMoney(oldData.GetMoney());
        newPlayer.Data.ResetForRespawn(newPlayer);

        player.GameObject.Destroy();

        BootLog.Info($"[Respawn] {player.PlayerName} respawned");
    }

    protected override void Shutdown()
    {
        EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
    }
}