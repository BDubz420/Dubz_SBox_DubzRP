using System.Collections.Generic;
using System.Linq;

namespace NewRP.Modules.Market;

public static class MarketRegistry
{
    private static readonly Dictionary<string, MarketItem> _items = new();

    public static IEnumerable<MarketItem> All => _items.Values;

    public static IEnumerable<MarketItem> GetByCategory( string category )
    {
        return _items.Values.Where( i => i.Category == category );
    }

    public static IEnumerable<string> Categories => _items.Values.Select( i => i.Category ).Distinct();

    public static void Register( MarketItem item )
    {
        if ( item == null ) return;
        _items[item.Id] = item;
    }

    public static MarketItem Get( string id )
    {
        return _items.TryGetValue( id, out var item ) ? item : null;
    }

    public static void Clear()
    {
        _items.Clear();
    }
}
