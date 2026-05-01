namespace NewRP.Modules.Inventory;

public sealed class WeaponSlot
{
    public string Category { get; }
    public string Label { get; }
    public string Weapon { get; set; }
    public bool HasWeapon => !string.IsNullOrEmpty( Weapon );

    public WeaponSlot( string category, string label = null )
    {
        Category = category;
        Label = label ?? category;
    }
}
