using Sandbox;
using NewRP.Framework.Modules;
using NewRP.Framework.Core;

namespace NewRP.Modules.Doors;

public sealed class DoorsModule : GameModule
{
    protected override void Initialize()
    {
        BootLog.Info("[Doors] Initialize");
    }

    protected override void PostStart()
    {
        BootLog.Info("[Doors] PostStart");

        var scene = Sandbox.Game.ActiveScene;

        if ( scene == null )
        {
            BootLog.Info("[Doors] No active scene yet!");
            return;
        }

        var go = scene.CreateObject();
        go.Name = "DoorKeyInput";
        go.AddComponent<DoorKeyInput>();
    }
}