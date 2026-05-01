using System;
using System.Collections.Generic;
using System.Linq;
using NewRP.Framework.Core;

namespace NewRP.Framework.Events;

public static class EventBus
{
    private static readonly Dictionary<Type, List<Delegate>> Subscribers = new();

    public static int SubscriptionCount
        => Subscribers.Values.Sum( x => x.Count );

    public static void Subscribe<T>( Action<T> action )
    {
        var type = typeof( T );

        if ( action is null )
            throw new ArgumentNullException( nameof(action) );

        if ( !Subscribers.TryGetValue( type, out var list ) )
        {
            list = new List<Delegate>();
            Subscribers[type] = list;
        }

        if ( list.Contains( action ) )
        {
            BootLog.EventBus( $"Duplicate subscription ignored for {type.Name}" );
            return;
        }

        list.Add( action );
        BootLog.EventBus( $"Subscribed → {type.Name} (listeners: {list.Count})" );
    }

    public static void Unsubscribe<T>( Action<T> action )
    {
        var type = typeof( T );

        if ( action is null )
            return;

        if ( !Subscribers.TryGetValue( type, out var list ) )
            return;

        if ( list.Remove( action ) )
        {
            BootLog.EventBus( $"Unsubscribed → {type.Name} (listeners: {list.Count})" );
        }

        if ( list.Count == 0 )
        {
            Subscribers.Remove( type );
            BootLog.EventBus( $"Removed empty event bucket → {type.Name}" );
        }
    }

    public static void Publish<T>( T ev )
    {
        var type = typeof( T );

        if ( !Subscribers.TryGetValue( type, out var list ) || list.Count == 0 )
        {
            BootLog.EventBus( $"Publish → {type.Name} (no listeners)" );
            return;
        }

        BootLog.EventBus( $"Publish → {type.Name} (listeners: {list.Count})" );

        var snapshot = list.ToArray();

        foreach ( var del in snapshot )
        {
            try
            {
                if ( del is Action<T> action )
                    action( ev );
            }
            catch ( Exception ex )
            {
                BootLog.Exception( $"Event handler failed for {type.Name}", ex );
            }
        }
    }

    public static void Clear()
    {
        var typeCount = Subscribers.Count;
        var subCount = SubscriptionCount;

        Subscribers.Clear();

        BootLog.EventBus( $"Cleared all subscriptions (types: {typeCount}, handlers: {subCount})" );
    }
}