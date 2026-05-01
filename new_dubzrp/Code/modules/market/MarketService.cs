using NewRP.Framework.Core;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.Market;

public static class MarketService
{
    public static bool TryPurchase( PlayerComponent buyer, MarketItem item )
    {
        if ( buyer?.Data == null || item == null )
            return false;

        if ( buyer.Data.GetMoney() < item.Price )
        {
            NotificationManager.Error( $"Not enough money. Need ${item.Price}, have ${buyer.Data.GetMoney()}" );
            return false;
        }

        if ( !buyer.Data.TakeMoney( item.Price ) )
        {
            NotificationManager.Error( "Transaction failed." );
            return false;
        }

        NotificationManager.Success( $"Purchased {item.Name} for ${item.Price}" );
        BootLog.Info( $"[Market] {buyer.PlayerName} purchased {item.Name} for ${item.Price}" );

        return true;
    }
}
