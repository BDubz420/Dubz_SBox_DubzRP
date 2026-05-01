using Sandbox;
using NewRP.Framework.Core;

namespace NewRP.Modules.Player;

public sealed class PrefabBootstrap : Component
{
    [Property] public GameObject CitizenPrefab { get; set; }
    [Property] public GameObject ThiefPrefab { get; set; }
    [Property] public GameObject PolicePrefab { get; set; }

    protected override void OnStart()
    {
        PrefabRegistry.Register("citizen", CitizenPrefab);
        PrefabRegistry.Register("thief", ThiefPrefab);
        PrefabRegistry.Register("police", PolicePrefab);

        BootLog.Info("[PrefabBootstrap] Registered prefabs");

        NewRP.Modules.Spawn.SpawnModule.OnPrefabsReady();
    }
}