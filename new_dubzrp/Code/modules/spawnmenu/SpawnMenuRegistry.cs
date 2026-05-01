using System.Collections.Generic;
using System.Linq;

namespace NewRP.Modules.SpawnMenu;

public static class SpawnMenuRegistry
{
    private static readonly Dictionary<string, List<SpawnableItem>> _categories = new();

    public static IEnumerable<string> Categories => _categories.Keys;

    public static IEnumerable<SpawnableItem> GetItems( string category )
    {
        return _categories.TryGetValue( category, out var items ) ? items : Enumerable.Empty<SpawnableItem>();
    }

    public static void RegisterCategory( string category, IEnumerable<SpawnableItem> items )
    {
        if ( !_categories.ContainsKey( category ) )
            _categories[category] = new List<SpawnableItem>();

        _categories[category].AddRange( items );
    }

    public static void Register( SpawnableItem item )
    {
        if ( item == null ) return;

        if ( !_categories.ContainsKey( item.Category ) )
            _categories[item.Category] = new List<SpawnableItem>();

        _categories[item.Category].Add( item );
    }

    public static void Clear()
    {
        _categories.Clear();
    }
}
