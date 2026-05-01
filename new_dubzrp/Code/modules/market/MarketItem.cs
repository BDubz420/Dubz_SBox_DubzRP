namespace NewRP.Modules.Market;

public sealed class MarketItem
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Category { get; }
    public int Price { get; }
    public string IconPath { get; }
    public string PrefabPath { get; }

    public MarketItem( string id, string name, string description, string category, int price, string iconPath = "", string prefabPath = "" )
    {
        Id = id;
        Name = name;
        Description = description;
        Category = category;
        Price = price;
        IconPath = iconPath;
        PrefabPath = prefabPath;
    }

    public override string ToString() => Name;
}
