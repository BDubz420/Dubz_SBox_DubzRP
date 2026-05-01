using System;
using System.Collections.Generic;
using System.Linq;
using NewRP.Framework.Core;
using NewRP.Modules.Player;
using NewRP.Modules.Admin;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Chat;

public static class ChatManager
{
    private static readonly List<ChatMessage> _messages = new();
    private static readonly Dictionary<string, ChatCommand> _commands = new();

    public static IReadOnlyList<ChatMessage> Messages => _messages;
    public static IReadOnlyDictionary<string, ChatCommand> Commands => _commands;

    public static event Action<ChatMessage> OnMessageReceived;

    private const int MaxMessages = 200;

    public static void RegisterCommand( ChatCommand command )
    {
        if ( command == null ) return;

        _commands[command.Name.ToLowerInvariant()] = command;
        BootLog.Info( $"[Chat] Registered command: /{command.Name}" );
    }

    public static void UnregisterCommand( string name )
    {
        _commands.Remove( name.ToLowerInvariant() );
    }

    public static void SendMessage( PlayerComponent sender, string text )
    {
        if ( string.IsNullOrWhiteSpace( text ) )
            return;

        if ( text.StartsWith( "/" ) )
        {
            HandleCommand( sender, text );
            return;
        }

        var senderName = sender?.Network?.Owner?.DisplayName ?? sender?.PlayerName ?? "Player";
        var jobColor = sender?.Data?.CurrentJob?.AccentColorHex ?? "#FFFFFF";

        var message = new ChatMessage( senderName, text, jobColor );
        AddMessage( message );
    }

    public static void SendSystemMessage( string text, string colorHex = "#FBBF24" )
    {
        var message = new ChatMessage( "Server", text, colorHex, true );
        AddMessage( message );
    }

    private static void AddMessage( ChatMessage message )
    {
        _messages.Add( message );

        if ( _messages.Count > MaxMessages )
            _messages.RemoveAt( 0 );

        OnMessageReceived?.Invoke( message );
    }

    private static void HandleCommand( PlayerComponent caller, string text )
    {
        var parts = text.TrimStart( '/' ).Split( ' ', StringSplitOptions.RemoveEmptyEntries );

        if ( parts.Length == 0 ) return;

        var commandName = parts[0].ToLowerInvariant();
        var args = parts.Skip( 1 ).ToArray();

        if ( !_commands.TryGetValue( commandName, out var command ) )
        {
            NotificationManager.Error( $"Unknown command: /{commandName}" );
            return;
        }

        if ( command.AdminOnly && !AdminService.IsAdmin( caller ) )
        {
            NotificationManager.Error( "You don't have permission to use this command." );
            return;
        }

        try
        {
            command.Execute( caller, args );
        }
        catch ( Exception ex )
        {
            BootLog.Exception( $"Command /{commandName} failed", ex );
            NotificationManager.Error( $"Command failed: {ex.Message}" );
        }
    }

    public static void Clear()
    {
        _messages.Clear();
        _commands.Clear();
    }
}
