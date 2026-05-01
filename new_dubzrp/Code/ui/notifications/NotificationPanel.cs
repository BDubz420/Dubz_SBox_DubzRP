using Sandbox.UI;
using NewRP.Modules.Notifications;

namespace NewRP.UI;

public sealed class NotificationPanel : Panel
{
    public NotificationPanel()
    {
        StyleSheet.Load( "/ui/notifications/notifications.scss" );
        AddClass( "notification-container" );

        NotificationManager.OnNotificationAdded += OnNotification;
    }

    private void OnNotification( Notification notification )
    {
        var item = AddChild<Panel>( "notification-item" );

        switch ( notification.Type )
        {
            case NotificationType.Success:
                item.AddClass( "success" );
                break;
            case NotificationType.Warning:
                item.AddClass( "warning" );
                break;
            case NotificationType.Error:
                item.AddClass( "error" );
                break;
            default:
                item.AddClass( "info" );
                break;
        }

        var icon = item.AddChild<Panel>( "icon" );
        var text = item.AddChild<Label>( "text" );
        text.Text = notification.Message;

        item.AddClass( "show" );
    }

    public override void Tick()
    {
        base.Tick();

        NotificationManager.Update();

        foreach ( var child in Children.ToList() )
        {
            if ( child.ChildrenCount == 0 )
                continue;

            var label = child.GetChild( 1 ) as Label;
            if ( label == null ) continue;

            var matching = NotificationManager.Active;
            bool found = false;

            foreach ( var n in matching )
            {
                if ( n.Message == label.Text )
                {
                    found = true;

                    if ( n.NormalizedTime > 0.8f )
                        child.AddClass( "fade-out" );

                    break;
                }
            }

            if ( !found )
                child.Delete();
        }
    }

    public override void OnDeleted()
    {
        NotificationManager.OnNotificationAdded -= OnNotification;
        base.OnDeleted();
    }
}
