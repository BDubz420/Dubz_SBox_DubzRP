using System.Collections.Generic;

namespace NewRP.Modules.SpawnMenu;

public static class ToolRegistry
{
    private static readonly Dictionary<string, ToolDefinition> _tools = new();

    public static IEnumerable<ToolDefinition> All => _tools.Values;

    public static void Register( ToolDefinition tool )
    {
        if ( tool == null ) return;
        _tools[tool.Id] = tool;
    }

    public static ToolDefinition Get( string id )
    {
        return _tools.TryGetValue( id, out var tool ) ? tool : null;
    }

    public static void Clear()
    {
        _tools.Clear();
    }
}
