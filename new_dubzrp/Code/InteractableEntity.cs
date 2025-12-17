using Sandbox;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// InteractableEntity: Tag-based system for defining how entities behave when interacted with.
/// Add this component to any entity that can be picked up, used, or interacted with.
/// </summary>
public class InteractableEntity : Component
{
    /// <summary>
    /// Tags that define what type of entity this is and how it should be handled.
    /// Examples: "weapon", "prop", "consumable", "useable", "money", "food", etc.
    /// </summary>
    [Property]
    public List<string> EntityTags { get; set; } = new List<string>();

    /// <summary>
    /// Display name for this entity (shown in inventory, UI, etc.)
    /// </summary>
    [Property]
    public string DisplayName { get; set; } = "Unknown Item";

    /// <summary>
    /// Description of the entity
    /// </summary>
    [Property]
    public string Description { get; set; } = "";

    /// <summary>
    /// Whether this entity can be picked up and placed in inventory
    /// </summary>
    [Property]
    public bool CanPickup { get; set; } = true;

    /// <summary>
    /// Whether this entity can be grabbed with hands (physics manipulation)
    /// </summary>
    [Property]
    public bool CanGrabWithHands { get; set; } = true;

    /// <summary>
    /// Maximum stack size in inventory (1 = no stacking)
    /// </summary>
    [Property]
    public int MaxStackSize { get; set; } = 1;

    /// <summary>
    /// Weight of the item (affects pickup restrictions)
    /// </summary>
    [Property]
    public float Weight { get; set; } = 1f;

    /// <summary>
    /// Prefab path for spawning this entity type
    /// </summary>
    [Property]
    public string PrefabPath { get; set; } = "";

    /// <summary>
    /// Icon texture path for inventory UI
    /// </summary>
    [Property]
    public string IconPath { get; set; } = "";

    /// <summary>
    /// Check if this entity has a specific tag
    /// </summary>
    public bool HasTag( string tag )
    {
        return EntityTags != null && EntityTags.Contains( tag, System.StringComparer.OrdinalIgnoreCase );
    }

    /// <summary>
    /// Check if this entity has any of the provided tags
    /// </summary>
    public bool HasAnyTag( params string[] tags )
    {
        if ( EntityTags == null || tags == null ) return false;
        return tags.Any( tag => EntityTags.Contains( tag, System.StringComparer.OrdinalIgnoreCase ) );
    }

    /// <summary>
    /// Check if this entity has all of the provided tags
    /// </summary>
    public bool HasAllTags( params string[] tags )
    {
        if ( EntityTags == null || tags == null ) return false;
        return tags.All( tag => EntityTags.Contains( tag, System.StringComparer.OrdinalIgnoreCase ) );
    }

    /// <summary>
    /// Add a tag to this entity
    /// </summary>
    public void AddTag( string tag )
    {
        if ( EntityTags == null ) EntityTags = new List<string>();
        if ( !EntityTags.Contains( tag, System.StringComparer.OrdinalIgnoreCase ) )
            EntityTags.Add( tag );
    }

    /// <summary>
    /// Remove a tag from this entity
    /// </summary>
    public void RemoveTag( string tag )
    {
        if ( EntityTags != null )
            EntityTags.RemoveAll( t => t.Equals( tag, System.StringComparison.OrdinalIgnoreCase ) );
    }

    /// <summary>
    /// Called when player interacts with this entity (presses E)
    /// Override this in derived classes for custom behavior
    /// </summary>
    public virtual void OnInteract( PlayerInventory playerInventory )
    {
        Log.Info( $"Interacting with {DisplayName} (Tags: {string.Join( ", ", EntityTags )})" );

        // Check for storage/shelf first
        if ( HasTag( "storage" ) || HasTag( "shelf" ) )
        {
            HandleStorageInteraction( playerInventory );
            return;
        }

        // Default behavior based on tags
        if ( HasTag( "money" ) || HasTag( "cash" ) )
        {
            HandleMoneyPickup( playerInventory );
        }
        else if ( HasTag( "consumable" ) || HasTag( "food" ) || HasTag( "drink" ) )
        {
            HandleConsumablePickup( playerInventory );
        }
        else if ( HasTag( "useable" ) )
        {
            HandleUseablePickup( playerInventory );
        }
        else if ( CanPickup )
        {
            HandleGenericPickup( playerInventory );
        }
    }

    /// <summary>
    /// Handle storage/shelf interaction - opens UI
    /// </summary>
    protected virtual void HandleStorageInteraction( PlayerInventory inventory )
    {
        var shelf = GameObject.Components.Get<Shelf>();
        if ( shelf != null )
        {
            shelf.OpenForPlayer( inventory );
        }
        else
        {
            Log.Warning( $"Storage entity {DisplayName} has no Shelf component!" );
        }
    }

    /// <summary>
    /// Handle money pickup - adds to wallet
    /// </summary>
    protected virtual void HandleMoneyPickup( PlayerInventory inventory )
    {
        var moneyStack = GameObject.Components.Get<MoneyStack>();
        var player = inventory.GameObject.Components.Get<Player>();
        
        if ( moneyStack != null && player != null )
        {
            moneyStack.Pickup( player );
        }
    }

    /// <summary>
    /// Handle consumable pickup - goes to inventory
    /// </summary>
    protected virtual void HandleConsumablePickup( PlayerInventory inventory )
    {
        if ( inventory.AddItemObject( this ) )
        {
            Log.Info( $"Picked up consumable: {DisplayName}" );
            GameObject.Enabled = false;
        }
        else
        {
            Log.Warning( $"Inventory full! Cannot pick up {DisplayName}" );
        }
    }

    /// <summary>
    /// Handle useable item pickup - goes to inventory
    /// </summary>
    protected virtual void HandleUseablePickup( PlayerInventory inventory )
    {
        if ( inventory.AddItemObject( this ) )
        {
            Log.Info( $"Picked up useable: {DisplayName}" );
            GameObject.Enabled = false;
        }
        else
        {
            Log.Warning( $"Inventory full! Cannot pick up {DisplayName}" );
        }
    }

    /// <summary>
    /// Handle generic item pickup
    /// </summary>
    protected virtual void HandleGenericPickup( PlayerInventory inventory )
    {
        if ( inventory.AddItemObject( this ) )
        {
            Log.Info( $"Picked up item: {DisplayName}" );
            GameObject.Enabled = false;
        }
        else
        {
            Log.Warning( $"Inventory full! Cannot pick up {DisplayName}" );
        }
    }

    /// <summary>
    /// Called when this item is equipped/used from inventory
    /// Override this for custom equip behavior
    /// </summary>
    public virtual void OnEquip( PlayerInventory inventory )
    {
        Log.Info( $"Equipped: {DisplayName}" );
        
        // Override this method in derived classes for custom equip behavior
    }

    /// <summary>
    /// Called when this item is unequipped
    /// Override this for custom unequip behavior
    /// </summary>
    public virtual void OnUnequip( PlayerInventory inventory )
    {
        Log.Info( $"Unequipped: {DisplayName}" );

        // Remove from hands
        if ( inventory.EquippedObject != null && inventory.EquippedObject == GameObject )
        {
            inventory.UnequipObject();
        }
    }

    protected override void OnStart()
    {
        base.OnStart();
        
        // Auto-detect some properties if not set
        if ( string.IsNullOrEmpty( DisplayName ) )
        {
            DisplayName = GameObject.Name;
        }
    }
}
