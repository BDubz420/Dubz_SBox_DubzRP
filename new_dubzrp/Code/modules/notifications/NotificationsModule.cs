using NewRP.Framework.Modules;
using NewRP.Framework.Core;

namespace NewRP.Modules.Notifications;

public sealed class NotificationsModule : GameModule
{
    protected override void Initialize()
    {
        NotificationManager.Clear();
        BootLog.Module( Id, "Notification system ready" );
    }

    protected override void Shutdown()
    {
        NotificationManager.Clear();
    }
}
