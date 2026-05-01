using System;
using System.Linq;
using Sandbox;
using NewRP.Framework.Modules;
using NewRP.Framework.Events;
using NewRP.Modules.Damage;

namespace NewRP.Framework.Core;

public sealed class ModuleBootstrap : Component
{
    [Property]
    public bool EnableBootLogging { get; set; } = true;

    protected override void OnAwake()
    {
        BootLog.Enabled = EnableBootLogging;

        BootLog.Info($"Bootstrap instance on: {GameObject}");

        var all = Scene.GetAllComponents<ModuleBootstrap>().ToList();
        BootLog.Info($"Bootstrap instances in scene: {all.Count}");

        foreach (var b in all)
        {
            BootLog.Info($" - {b.GameObject}");
        }

        if (all.Count > 1 && all[0] != this)
        {
            BootLog.Error($"Duplicate bootstrap detected — destroying {GameObject}");
            Destroy();
            return;
        }

        try
        {
            BootLog.BeginSession("NewRP Boot Sequence Start");

            ResetFrameworkState();
            RegisterModules();

            ModuleManager.Validate();
            ModuleManager.Boot();

            BootLog.Success($"Boot complete. Loaded modules: {ModuleManager.All.Count}");
        }
        catch (Exception ex)
        {
            BootLog.Exception("BOOT FAILED HARD", ex);
            throw;
        }
    }

    private static void ResetFrameworkState()
    {
        BootLog.Info("Resetting framework state...");

        EventBus.Clear();
        ModuleManager.Clear();

        BootLog.Success("Framework state reset.");
    }

    private static void RegisterModules()
    {
        BootLog.Info("Auto-registering modules...");
        ModuleLoader.Load();
        ModuleManager.BuildModules();
    }
}