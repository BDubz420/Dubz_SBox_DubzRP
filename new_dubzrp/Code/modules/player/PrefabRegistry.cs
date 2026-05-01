using System.Collections.Generic;
using Sandbox;

namespace NewRP.Modules.Player;

public static class PrefabRegistry
{
    private static Dictionary<string, GameObject> _prefabs = new();

    public static void Register(string id, GameObject prefab)
    {
        if (string.IsNullOrEmpty(id) || prefab == null)
            return;

        _prefabs[id] = prefab;
    }

    public static GameObject Get(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        return _prefabs.TryGetValue(id, out var prefab) ? prefab : null;
    }
}