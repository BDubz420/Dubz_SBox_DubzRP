using Sandbox;
using NewRP.Framework.Modules;

namespace NewRP.Modules.Interaction;

public sealed class InteractionModule : GameModule
{
    protected override void PostStart()
    {
        var go = Sandbox.Game.ActiveScene.CreateObject();
        go.AddComponent<InteractionRunner>();
    }
}