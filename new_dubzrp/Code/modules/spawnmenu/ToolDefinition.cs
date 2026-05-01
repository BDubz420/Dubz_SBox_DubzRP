namespace NewRP.Modules.SpawnMenu;

public sealed class ToolDefinition
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }

    public ToolDefinition( string id, string name, string description )
    {
        Id = id;
        Name = name;
        Description = description;
    }
}
