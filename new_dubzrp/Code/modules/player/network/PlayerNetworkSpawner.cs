using Sandbox;
using System.Collections.Generic;
using NewRP.Modules.Player;

public sealed class PlayerNetworkSpawner : Component
{
    private HashSet<Connection> _spawned = new();

    protected override void OnUpdate()
    {
        if (!Networking.IsHost)
            return;

        foreach (var conn in Connection.All)
        {
            if (_spawned.Contains(conn))
                continue;

            SpawnFor(conn);
        }
    }

    private async void SpawnFor(Connection conn)
    {
        var go = await SpawnService.SpawnPlayerForConnection(conn);

        if (go == null)
            return;

        _spawned.Add(conn);

        Log.Info($"[Net] Spawned player for {conn.DisplayName}");
    }
}