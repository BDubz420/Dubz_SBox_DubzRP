using Sandbox;
using Sandbox.UI;
using System;
using System.Collections.Generic;

namespace NewRP.UI;

public static class UIRegistry
{
    private static Panel _root;

    private static readonly Dictionary<Type, Panel> _activePanels = new();

    private static Panel _hudLayer;
    private static Panel _menuLayer;
    private static Panel _overlayLayer;

    public static bool IsInitialized => _root != null;

    public static void Initialize(Panel root)
    {
        if (_root != null)
            return;

        _root = root;

        BuildLayers();

        Log.Info("[UI] Registry initialized");

        Create<HudPanel>();
    }

    public static void Reset()
    {
        foreach (var panel in _activePanels.Values)
            panel?.Delete();

        _activePanels.Clear();
        _root = null;
    }

    private static void BuildLayers()
    {
        _hudLayer = CreateLayer(0);
        _menuLayer = CreateLayer(10);
        _overlayLayer = CreateLayer(20);
    }

    private static Panel CreateLayer(int z)
    {
        var panel = new Panel
        {
            Parent = _root
        };

        panel.Style.Position = PositionMode.Absolute;
        panel.Style.Width = Length.Percent(100);
        panel.Style.Height = Length.Percent(100);
        panel.Style.ZIndex = z;

        return panel;
    }

    public static T Create<T>() where T : Panel, new()
    {
        return Create<T>(UILayer.Hud);
    }

    public static T Create<T>(UILayer layer) where T : Panel, new()
    {
        if (_root == null)
            throw new Exception("[UI] UIRegistry not initialized");

        var type = typeof(T);

        if (_activePanels.TryGetValue(type, out var existing))
            return (T)existing;

        var panel = new T
        {
            Parent = GetLayer(layer)
        };

        _activePanels[type] = panel;

        Log.Info($"[UI] Created: {type.Name}");

        return panel;
    }

    public static void Destroy<T>() where T : Panel
    {
        var type = typeof(T);

        if (!_activePanels.TryGetValue(type, out var panel))
            return;

        panel.Delete();
        _activePanels.Remove(type);
    }

    public static void Toggle<T>(UILayer layer = UILayer.Menu) where T : Panel, new()
    {
        var type = typeof(T);

        if (_activePanels.ContainsKey(type))
        {
            Destroy<T>();
            return;
        }

        Create<T>(layer);
    }

    public static T Get<T>() where T : Panel
    {
        var type = typeof(T);

        if (_activePanels.TryGetValue(type, out var panel))
            return (T)panel;

        return null;
    }

    private static Panel GetLayer(UILayer layer)
    {
        return layer switch
        {
            UILayer.Hud => _hudLayer,
            UILayer.Menu => _menuLayer,
            UILayer.Overlay => _overlayLayer,
            _ => _hudLayer
        };
    }
}

public enum UILayer
{
    Hud,
    Menu,
    Overlay
}