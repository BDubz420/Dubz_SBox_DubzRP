namespace NewRP.Modules.SpawnMenu;

public sealed class SpawnableItem
{
    public string Id { get; }
    public string Name { get; }
    public string ModelPath { get; }
    public string Category { get; }

    public SpawnableItem( string id, string name, string modelPath, string category )
    {
        Id = id;
        Name = name;
        ModelPath = modelPath;
        Category = category;
    }
}
