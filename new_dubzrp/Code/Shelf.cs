using Sandbox;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Shelf: A storage container that players can interact with to store items.
/// Small shelf (shelf_b) = 5 slots, Large shelf (shelf_a) = 10 slots
/// </summary>
[Title( "Shelf Storage" ), Category( "Inventory" )]
public class Shelf : Component
{
	[Property]
	public int SlotCount { get; set; } = 5; // Default to small shelf

	[Property]
	public string ShelfName { get; set; } = "Shelf";

	public InventorySlot[] Slots { get; private set; }

	protected override void OnStart()
	{
		base.OnStart();

		// Initialize slots
		Slots = new InventorySlot[SlotCount];
		for ( int i = 0; i < SlotCount; i++ )
		{
			Slots[i] = new InventorySlot();
		}

		// Auto-setup InteractableEntity if it doesn't exist
		var interactable = GameObject.Components.Get<InteractableEntity>();
		if ( interactable == null )
		{
			interactable = GameObject.Components.Create<InteractableEntity>();
			interactable.DisplayName = ShelfName;
			interactable.Description = "Press E to open";
			interactable.CanPickup = false;
			interactable.CanGrabWithHands = false;
			interactable.EntityTags = new List<string> { "storage", "shelf" };
		}

		Log.Info( $"Shelf '{ShelfName}' initialized with {SlotCount} slots" );
	}

	/// <summary>
	/// Add an item to the first available slot
	/// </summary>
	public bool AddItem( string itemName, int quantity, GameObject itemObject, InteractableEntity itemEntity )
	{
		// Try to stack with existing item
		for ( int i = 0; i < SlotCount; i++ )
		{
			if ( !Slots[i].IsEmpty && Slots[i].ItemName == itemName )
			{
				if ( itemEntity != null && Slots[i].Quantity < itemEntity.MaxStackSize )
				{
					int spaceLeft = itemEntity.MaxStackSize - Slots[i].Quantity;
					int toAdd = System.Math.Min( quantity, spaceLeft );
					Slots[i].Quantity += toAdd;
					quantity -= toAdd;

					if ( quantity <= 0 ) return true;
				}
			}
		}

		// Add to empty slot
		for ( int i = 0; i < SlotCount; i++ )
		{
			if ( Slots[i].IsEmpty )
			{
				Slots[i].ItemName = itemName;
				Slots[i].Quantity = quantity;
				Slots[i].ItemObject = itemObject;
				Slots[i].ItemEntity = itemEntity;
				return true;
			}
		}

		return false; // No space
	}

	/// <summary>
	/// Remove an item from a specific slot
	/// </summary>
	public bool RemoveItem( int slot, int quantity = -1 )
	{
		if ( slot < 0 || slot >= SlotCount || Slots[slot].IsEmpty ) return false;

		if ( quantity < 0 ) quantity = Slots[slot].Quantity;

		Slots[slot].Quantity -= quantity;
		if ( Slots[slot].Quantity <= 0 )
		{
			Slots[slot].ItemName = "";
			Slots[slot].Quantity = 0;
			Slots[slot].ItemObject = null;
			Slots[slot].ItemEntity = null;
		}

		return true;
	}

	/// <summary>
	/// Open the shelf UI for a player
	/// </summary>
	public void OpenForPlayer( PlayerInventory playerInventory )
	{
		if ( playerInventory == null )
		{
			Log.Warning( "Shelf.OpenForPlayer: playerInventory is null" );
			return;
		}

		Log.Info( $"Shelf.OpenForPlayer: Opening shelf '{ShelfName}' for player" );

		// Find ShelfUI component - check all of them
		var allShelfUIs = Scene.GetAllComponents<ShelfUI>().ToArray();
		Log.Info( $"Shelf: Found {allShelfUIs.Length} ShelfUI components in scene" );
		
		foreach ( var ui in allShelfUIs )
		{
			Log.Info( $"Shelf: ShelfUI Panel null: {ui.Panel == null}, Enabled: {ui.Enabled}" );
		}
		
		var shelfUI = allShelfUIs.FirstOrDefault( ui => ui.Panel != null );
		if ( shelfUI != null )
		{
			Log.Info( $"Shelf: Found ShelfUI with valid Panel, calling OpenShelf" );
			shelfUI.OpenShelf( this, playerInventory );
		}
		else
		{
			Log.Error( "Shelf: No ShelfUI with valid Panel found! Make sure HudRoot creates ShelfUI on a GameObject with ScreenPanel." );
		}
	}
}
