using System;
using System.Diagnostics;
using Sandbox;

namespace NewRP.Framework.Core;

public static class BootLog
{
    public static bool Enabled { get; set; } = true;
    public static bool IncludeTimestamps { get; set; } = true;

    private static readonly Stopwatch Stopwatch = Stopwatch.StartNew();
    private static string _sessionId = Guid.NewGuid().ToString("N")[..8];

    private static string Prefix
    {
        get
        {
            if ( IncludeTimestamps )
                return $"[{Stopwatch.ElapsedMilliseconds,6}ms] [BOOT:{_sessionId}]";

            return $"[BOOT:{_sessionId}]";
        }
    }

    public static void BeginSession( string context = "Boot Session" )
    {
        _sessionId = Guid.NewGuid().ToString("N")[..8];
        Stopwatch.Restart();
        Info( $"=== {context} ===" );
    }

    public static void Info( string msg )
    {
        if ( !Enabled ) return;
        Log.Info( $"{Prefix} {msg}" );
    }

    public static void Success( string msg )
    {
        if ( !Enabled ) return;
        Log.Info( $"{Prefix} ✔ {msg}" );
    }

    public static void Warning( string msg )
    {
        if ( !Enabled ) return;
        Log.Warning( $"{Prefix} ⚠ {msg}" );
    }

    public static void Error( string msg )
    {
        if ( !Enabled ) return;
        Log.Error( $"{Prefix} ❌ {msg}" );
    }

    public static void Exception( string context, Exception ex )
    {
        if ( !Enabled ) return;
        Log.Error( $"{Prefix} ❌ {context}\n{ex}" );
    }

    public static void Stage( string stage )
    {
        if ( !Enabled ) return;
        Log.Info( $"{Prefix} [Stage] {stage}" );
    }

    public static void Module( string name, string stage )
    {
        if ( !Enabled ) return;
        Log.Info( $"{Prefix} [Module:{name}] → {stage}" );
    }

    public static void ModuleError( string name, Exception ex )
    {
        if ( !Enabled ) return;
        Log.Error( $"{Prefix} [Module:{name}] → FAILED ❌\n{ex}" );
    }

    public static void EventBus( string msg )
    {
        if ( !Enabled ) return;
        Log.Info( $"{Prefix} [EventBus] {msg}" );
    }
}