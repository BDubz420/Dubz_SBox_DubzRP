using System;
using System.Collections.Generic;
using NewRP.Framework.Core;

namespace NewRP.Modules.Notifications;

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error
}

public sealed class Notification
{
    public string Message { get; }
    public NotificationType Type { get; }
    public float Duration { get; }
    public float CreatedAt { get; }

    public Notification( string message, NotificationType type = NotificationType.Info, float duration = 4f )
    {
        Message = message;
        Type = type;
        Duration = duration;
        CreatedAt = Sandbox.Time.Now;
    }

    public bool IsExpired => Sandbox.Time.Now - CreatedAt > Duration;
    public float TimeRemaining => Duration - (Sandbox.Time.Now - CreatedAt);
    public float NormalizedTime => Math.Clamp( (Sandbox.Time.Now - CreatedAt) / Duration, 0f, 1f );
}

public static class NotificationManager
{
    private static readonly List<Notification> _active = new();

    public static IReadOnlyList<Notification> Active => _active;
    public static event Action<Notification> OnNotificationAdded;

    public static void Send( string message, NotificationType type = NotificationType.Info, float duration = 4f )
    {
        var notification = new Notification( message, type, duration );
        _active.Add( notification );
        OnNotificationAdded?.Invoke( notification );

        BootLog.Info( $"[Notification] [{type}] {message}" );
    }

    public static void Info( string message ) => Send( message, NotificationType.Info );
    public static void Success( string message ) => Send( message, NotificationType.Success );
    public static void Warning( string message ) => Send( message, NotificationType.Warning );
    public static void Error( string message ) => Send( message, NotificationType.Error );

    public static void Update()
    {
        _active.RemoveAll( n => n.IsExpired );
    }

    public static void Clear()
    {
        _active.Clear();
    }
}
