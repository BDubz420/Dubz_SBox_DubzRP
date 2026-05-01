using Sandbox;
using NewRP.Framework.Entities;

namespace NewRP.Modules.Player;

public class SpawnPointComponent : GameComponent
{
    protected override void OnStart()
    {
        SpawnPointService.Register(GameObject);
    }

    protected override void OnDestroy()
    {
        SpawnPointService.Unregister(GameObject);
    }
}