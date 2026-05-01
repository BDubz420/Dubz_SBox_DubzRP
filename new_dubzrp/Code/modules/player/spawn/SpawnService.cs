using Sandbox;
using NewRP.Framework.Core;
using NewRP.Modules.Jobs;
using System.Threading.Tasks;

namespace NewRP.Modules.Player;

public static class SpawnService
{
    public static async Task<GameObject> SpawnPlayer(PlayerComponent oldPlayer, Job jobOverride = null)
    {
        var job = jobOverride ?? oldPlayer?.Data?.CurrentJob;

        var prefabId = job?.PrefabId ?? "citizen";

        BootLog.Info($"[Spawn] Using prefab id: {prefabId}");
        var prefab = PrefabRegistry.Get(prefabId);

        if (prefab == null)
        {
            BootLog.Error($"[Spawn] Missing prefab: {prefabId}");
            return null;
        }

        GameObject spawn = null;
        int attempts = 0;

        while ((spawn = SpawnPointService.GetSpawnPoint(Sandbox.Game.ActiveScene)) == null)
        {
            await Task.Delay(10);
            attempts++;

            if (attempts > 500)
            {
                BootLog.Error("[Spawn] Timed out waiting for spawn point");
                return null;
            }
        }

        var go = prefab.Clone(spawn.WorldPosition);
        go.WorldRotation = spawn.WorldRotation;

        return go;
    }

    public static void MoveToSpawn(GameObject go)
    {
        // No-op for now. SpawnPlayer already places at the correct spawn point.
    }

    public static async Task<GameObject> SpawnPlayerForConnection(Connection conn)
    {
        var go = await SpawnPlayer(null);

        if (go == null)
            return null;

        go.NetworkSpawn(conn);

        return go;
    }
}