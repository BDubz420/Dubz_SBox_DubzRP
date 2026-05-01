using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Sandbox;
using NewRP.Framework.Core;
using NewRP.Modules.Player;

namespace NewRP.Modules.Admin;

public static class AdminService
{
    private static readonly HashSet<long> _admins = new();
    private static readonly Dictionary<long, BanRecord> _bans = new();

    public static IReadOnlyCollection<long> Admins => _admins;

    public static bool IsAdmin( PlayerComponent player )
    {
        if ( player == null ) return false;

        var conn = player.Network?.Owner;
        if ( conn == null ) return false;

        return _admins.Contains( conn.SteamId );
    }

    public static bool IsAdmin( long steamId )
    {
        return _admins.Contains( steamId );
    }

    public static void AddAdmin( long steamId )
    {
        _admins.Add( steamId );
        Save();
        BootLog.Info( $"[Admin] Added admin: {steamId}" );
    }

    public static void RemoveAdmin( long steamId )
    {
        _admins.Remove( steamId );
        Save();
        BootLog.Info( $"[Admin] Removed admin: {steamId}" );
    }

    public static bool IsBanned( long steamId )
    {
        if ( !_bans.TryGetValue( steamId, out var record ) )
            return false;

        if ( record.ExpiresAt.HasValue && DateTime.UtcNow > record.ExpiresAt.Value )
        {
            _bans.Remove( steamId );
            Save();
            return false;
        }

        return true;
    }

    public static void Ban( long steamId, string reason, TimeSpan? duration = null )
    {
        var record = new BanRecord
        {
            SteamId = steamId,
            Reason = reason,
            BannedAt = DateTime.UtcNow,
            ExpiresAt = duration.HasValue ? DateTime.UtcNow + duration.Value : null
        };

        _bans[steamId] = record;
        Save();
        BootLog.Info( $"[Admin] Banned {steamId}: {reason}" );
    }

    public static void Unban( long steamId )
    {
        _bans.Remove( steamId );
        Save();
        BootLog.Info( $"[Admin] Unbanned {steamId}" );
    }

    public static void KickPlayer( PlayerComponent target, string reason = "Kicked by admin" )
    {
        if ( target == null ) return;

        var conn = target.Network?.Owner;
        if ( conn == null ) return;

        BootLog.Info( $"[Admin] Kicked {target.PlayerName}: {reason}" );
        conn.Disconnect();
    }

    public static void SetNoclip( PlayerComponent target, bool enabled )
    {
        if ( target == null ) return;

        var cc = target.GameObject.Components.Get<CharacterController>();
        if ( cc != null )
            cc.Enabled = !enabled;

        var noclip = target.GameObject.Components.GetOrCreate<NoclipController>();
        noclip.Enabled = enabled;

        BootLog.Info( $"[Admin] Noclip {(enabled ? "enabled" : "disabled")} for {target.PlayerName}" );
    }

    public static void GodMode( PlayerComponent target, bool enabled )
    {
        if ( target?.Data == null ) return;

        target.Data.SetGodMode( enabled );
        BootLog.Info( $"[Admin] God mode {(enabled ? "enabled" : "disabled")} for {target.PlayerName}" );
    }

    public static void Save()
    {
        try
        {
            var data = new AdminSaveData
            {
                AdminIds = _admins.ToList(),
                Bans = _bans.Values.ToList()
            };

            var json = JsonSerializer.Serialize( data );
            FileSystem.Data.WriteAllText( "admin_data.json", json );
        }
        catch ( Exception e )
        {
            BootLog.Warning( $"[Admin] Save failed: {e.Message}" );
        }
    }

    public static void Load()
    {
        try
        {
            if ( !FileSystem.Data.FileExists( "admin_data.json" ) )
                return;

            var json = FileSystem.Data.ReadAllText( "admin_data.json" );
            var data = JsonSerializer.Deserialize<AdminSaveData>( json );

            if ( data == null ) return;

            _admins.Clear();
            foreach ( var id in data.AdminIds )
                _admins.Add( id );

            _bans.Clear();
            foreach ( var ban in data.Bans )
                _bans[ban.SteamId] = ban;

            BootLog.Info( $"[Admin] Loaded {_admins.Count} admins, {_bans.Count} bans" );
        }
        catch ( Exception e )
        {
            BootLog.Warning( $"[Admin] Load failed: {e.Message}" );
        }
    }

    public static void Clear()
    {
        _admins.Clear();
        _bans.Clear();
    }

    private class AdminSaveData
    {
        public List<long> AdminIds { get; set; } = new();
        public List<BanRecord> Bans { get; set; } = new();
    }
}

public class BanRecord
{
    public long SteamId { get; set; }
    public string Reason { get; set; }
    public DateTime BannedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
