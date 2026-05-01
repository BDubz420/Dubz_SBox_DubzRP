using Sandbox;
using NewRP.Framework.Modules;
using NewRP.Modules.Economy;

namespace NewRP.Modules.Economy;

public sealed class EconomyTickerComponent : Component
{
    protected override void OnUpdate()
    {
        if (!Networking.IsHost)
            return;

        var module = ModuleManager.Get<EconomyModule>();

        if (module == null)
            return;

        module.Update(Time.Delta);
    }
}