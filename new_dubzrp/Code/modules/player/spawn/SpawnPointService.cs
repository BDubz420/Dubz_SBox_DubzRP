using Sandbox;
using System.Collections.Generic;
using System.Linq;

namespace NewRP.Modules.Player;

public static class SpawnPointService
{
    private static readonly List<GameObject> _spawnPoints = new();

    public static void Register(GameObject gameObject)
    {
        if (gameObject == null || !gameObject.IsValid())
            return;

        if (_spawnPoints.Contains(gameObject))
            return;

        _spawnPoints.Add(gameObject);
        Log.Info($"[SpawnPointService] Registered spawn point: {gameObject.Name}");
    }

    public static void Unregister(GameObject gameObject)
    {
        if (gameObject == null)
            return;

        _spawnPoints.Remove(gameObject);
        Log.Info($"[SpawnPointService] Unregistered spawn point: {gameObject.Name}");
    }

    public static GameObject GetSpawnPoint(Scene scene)
    {
        var valid = _spawnPoints
            .Where(x => x != null && x.IsValid())
            .ToList();

        if (valid.Count == 0)
            return null;

        return valid[0];
    }
}