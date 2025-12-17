using System;
using Sandbox;
using Sandbox.UI;

/// <summary>
/// ShelfUI: UI component for shelf inventory management
/// Allows players to transfer items between inventory and shelf
/// </summary>
public sealed class ShelfUI : PanelComponent
{
	private Panel mainPanel;
	private Panel shelfSlotsPanel;
	private Label titleLabel;
	private Panel closeButton;
	private Panel dragGhostPanel;
	private Panel dimOverlay;
	private Panel discardBox;
	private Label discardLabel;

	private Panel[] shelfSlotPanels;

	private Shelf currentShelf;
	private PlayerInventory currentPlayerInventory;

	public bool IsOpen => isOpen;
	public bool IsDragging => isDragging;
	private bool isOpen = false;
	
	// Drag state
	private bool isDragging = false;
	private int dragSourceSlot = -1;
	private bool dragFromShelf = false;
	private Vector2 lastMousePos = Vector2.Zero;

	protected override void OnTreeFirstBuilt()
	{
		base.OnTreeFirstBuilt();

		if ( Panel == null )
		{
			Log.Error( "ShelfUI: Panel is null!" );
			return;
		}

		Log.Info( "ShelfUI: Loading stylesheet..." );
		Panel.StyleSheet.Load( "/UI/ShelfUI.scss" );
		Log.Info( "ShelfUI: Building UI..." );
		BuildUI();
		mainPanel.Style.Display = DisplayMode.None;
		dimOverlay.Style.Display = DisplayMode.None;
		Log.Info( "ShelfUI: Initialization complete" );
	}

	private void BuildUI()
	{
		var root = Panel;
		root.Style.Width = Length.Percent( 100 );
		root.Style.Height = Length.Percent( 100 );
		root.Style.Position = PositionMode.Absolute;
		root.Style.Left = 0;
		root.Style.Top = 0;
		root.Style.PointerEvents = PointerEvents.None;
		root.Style.ZIndex = 100;

		// Dim overlay behind shelf
		dimOverlay = new Panel();
		dimOverlay.Parent = root;
		dimOverlay.AddClass( "shelf-dim-overlay" );
		dimOverlay.Style.Position = PositionMode.Absolute;
		dimOverlay.Style.Width = Length.Percent( 100 );
		dimOverlay.Style.Height = Length.Percent( 100 );
		dimOverlay.Style.BackgroundColor = Color.FromRgba( 0x00000099 ); // Semi-transparent black
		dimOverlay.Style.ZIndex = 50; // Below HUD (100) but above everything else
		dimOverlay.Style.PointerEvents = PointerEvents.None; // Don't block HUD interactions

		// Container centered on screen
		mainPanel = new Panel();
		mainPanel.Parent = root;
		mainPanel.AddClass( "shelf-container" );
		mainPanel.Style.Position = PositionMode.Absolute;
		mainPanel.Style.Top = Length.Percent( 50 );
		mainPanel.Style.Left = Length.Percent( 50 );
		mainPanel.Style.MarginLeft = Length.Pixels( -400 ); // Center (800px wide / 2)
		mainPanel.Style.MarginTop = Length.Pixels( -200 ); // Center vertically
		mainPanel.Style.Width = Length.Pixels( 800 );
		mainPanel.Style.BackgroundColor = Color.FromRgba( 0x1E1E1EB3 ); // Match HUD background
		mainPanel.Style.Padding = Length.Pixels( 20 );
		mainPanel.Style.Display = DisplayMode.None;
		mainPanel.Style.FlexDirection = FlexDirection.Column;
		mainPanel.Style.AlignItems = Align.Center;
		mainPanel.Style.PointerEvents = PointerEvents.All;
		mainPanel.Style.ZIndex = 150; // Above HUD and dim overlay

		// Title bar (centered)
		var titleBar = new Panel();
		titleBar.Parent = mainPanel;
		titleBar.Style.Width = Length.Percent( 100 );
		titleBar.Style.Display = DisplayMode.Flex;
		titleBar.Style.FlexDirection = FlexDirection.Row;
		titleBar.Style.JustifyContent = Justify.Center; // Center the title
		titleBar.Style.AlignItems = Align.Center;
		titleBar.Style.MarginBottom = Length.Pixels( 20 );
		titleBar.Style.PaddingBottom = Length.Pixels( 15 );
		titleBar.Style.BorderBottomWidth = 2;
		titleBar.Style.BorderBottomColor = Color.FromRgba( 0x666666ff );

		// Title (centered)
		titleLabel = new Label();
		titleLabel.Parent = titleBar;
		titleLabel.Style.FontColor = Color.White;
		titleLabel.Style.FontSize = Length.Pixels( 24 );
		titleLabel.Style.FontWeight = 700;
		titleLabel.Style.TextAlign = TextAlign.Center;
		titleLabel.Style.TextShadow = new ShadowList
		{
			new Shadow
			{
				Color = Color.Black,
				Blur = 6,
				OffsetX = 2,
				OffsetY = 2
			}
		};
		titleLabel.Text = "SHELF STORAGE";

		// Shelf slots container
		shelfSlotsPanel = new Panel();
		shelfSlotsPanel.Parent = mainPanel;
		shelfSlotsPanel.Style.Display = DisplayMode.Flex;
		shelfSlotsPanel.Style.FlexDirection = FlexDirection.Row;
		shelfSlotsPanel.Style.FlexWrap = Wrap.Wrap;
		shelfSlotsPanel.Style.AlignItems = Align.Center;
		shelfSlotsPanel.Style.JustifyContent = Justify.Center;
		shelfSlotsPanel.Style.MaxWidth = Length.Pixels( 650 );
		shelfSlotsPanel.Style.MarginBottom = Length.Pixels( 20 );

		// Close button at bottom center
		closeButton = new Panel();
		closeButton.Parent = mainPanel;
		closeButton.AddClass( "shelf-close-button" );
		closeButton.Style.Width = Length.Pixels( 120 );
		closeButton.Style.Height = Length.Pixels( 40 );
		closeButton.Style.BackgroundColor = Color.FromRgba( 0x3399FFff ); // Blue like selector highlight
		closeButton.Style.Display = DisplayMode.Flex;
		closeButton.Style.AlignItems = Align.Center;
		closeButton.Style.JustifyContent = Justify.Center;
		closeButton.Style.PointerEvents = PointerEvents.All;

		var closeLabel = new Label();
		closeLabel.Parent = closeButton;
		closeLabel.Style.FontColor = Color.White;
		closeLabel.Style.FontSize = Length.Pixels( 16 );
		closeLabel.Style.FontWeight = 700;
		closeLabel.Text = "DONE";

		// Add click handler for close button
		closeButton.AddEventListener( "onclick", ( PanelEvent e ) =>
		{
			Log.Info( "ShelfUI: Done button clicked" );
			CloseShelf();
			e.StopPropagation();
		} );

		// Hover effect for close button
		closeButton.AddEventListener( "onmouseover", ( PanelEvent e ) =>
		{
			closeButton.Style.BackgroundColor = Color.FromRgba( 0x44AAFFff ); // Lighter blue
		} );

		closeButton.AddEventListener( "onmouseout", ( PanelEvent e ) =>
		{
			closeButton.Style.BackgroundColor = Color.FromRgba( 0x3399FFff );
		} );

		// Discard box in bottom right corner
		discardBox = new Panel();
		discardBox.Parent = root;
		discardBox.AddClass( "discard-box" );
		discardBox.Style.Position = PositionMode.Absolute;
		discardBox.Style.Bottom = Length.Pixels( 120 ); // Above HUD
		discardBox.Style.Right = Length.Pixels( 30 );
		discardBox.Style.Width = Length.Pixels( 70 ); // Match slot size
		discardBox.Style.Height = Length.Pixels( 70 ); // Match slot size
		discardBox.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		discardBox.Style.BorderWidth = 2;
		discardBox.Style.BorderColor = Color.FromRgba( 0xCC3333ff ); // Red to indicate delete
		discardBox.Style.Display = DisplayMode.None; // Hidden by default
		discardBox.Style.FlexDirection = FlexDirection.Column;
		discardBox.Style.AlignItems = Align.Center;
		discardBox.Style.JustifyContent = Justify.Center;
		discardBox.Style.PointerEvents = PointerEvents.All;
		discardBox.Style.ZIndex = 150; // Same level as mainPanel

		discardLabel = new Label();
		discardLabel.Parent = discardBox;
		discardLabel.Style.FontColor = Color.FromRgba( 0xCC3333ff );
		discardLabel.Style.FontSize = Length.Pixels( 10 ); // Smaller to fit
		discardLabel.Style.FontWeight = 700;
		discardLabel.Style.TextAlign = TextAlign.Center;
		discardLabel.Text = "DISCARD";

		var trashIcon = new Label();
		trashIcon.Parent = discardBox;
		trashIcon.Style.FontColor = Color.FromRgba( 0xCC3333ff );
		trashIcon.Style.FontSize = Length.Pixels( 24 ); // Smaller to fit
		trashIcon.Style.FontWeight = 700;
		trashIcon.Text = "✖"; // X icon

		// Hover effect for discard box
		discardBox.AddEventListener( "onmouseover", ( PanelEvent e ) =>
		{
			discardBox.Style.BorderColor = Color.FromRgba( 0xFF4444ff );
			discardBox.Style.BorderWidth = 3;
		} );

		discardBox.AddEventListener( "onmouseout", ( PanelEvent e ) =>
		{
			discardBox.Style.BorderColor = Color.FromRgba( 0xCC3333ff );
			discardBox.Style.BorderWidth = 2;
		} );

		// Handle item drop on discard box
		discardBox.AddEventListener( "onmouseup", ( PanelEvent e ) =>
		{
			if ( isDragging )
			{
				DiscardDraggedItem();
				e.StopPropagation();
			}
		} );

		// Drag ghost panel (follows cursor when dragging)
		dragGhostPanel = new Panel();
		dragGhostPanel.Parent = root;
		dragGhostPanel.Style.Position = PositionMode.Absolute;
		dragGhostPanel.Style.Width = Length.Pixels( 70 );
		dragGhostPanel.Style.Height = Length.Pixels( 70 );
		dragGhostPanel.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AEE );
		dragGhostPanel.Style.BorderWidth = 2;
		dragGhostPanel.Style.BorderColor = Color.FromRgba( 0x00FF00ff );
		dragGhostPanel.Style.Display = DisplayMode.None;
		dragGhostPanel.Style.FlexDirection = FlexDirection.Column;
		dragGhostPanel.Style.AlignItems = Align.Center;
		dragGhostPanel.Style.JustifyContent = Justify.Center;
		dragGhostPanel.Style.PointerEvents = PointerEvents.None;
		dragGhostPanel.Style.ZIndex = 1000;
		dragGhostPanel.Style.Opacity = 0.7f;

		Log.Info( "ShelfUI: Build complete!" );
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();

		if ( !isOpen )
		{
			return;
		}

		// ESC to close - check for escape key directly
		if ( Input.Down( "menu" ) )
		{
			Log.Info( "ShelfUI: ESC/menu button down, closing shelf" );
			CancelDrag();
			CloseShelf();
			return;
		}

		// Update drag ghost position
		if ( isDragging )
		{
			var mousePos = Mouse.Position;
			lastMousePos = mousePos;
			
			// Position ghost panel at cursor (offset so it's centered)
			dragGhostPanel.Style.Left = Length.Pixels( mousePos.x - 35 );
			dragGhostPanel.Style.Top = Length.Pixels( mousePos.y - 35 );
			
			// Cancel drag on right click
			if ( Input.Down( "attack2" ) )
			{
				CancelDrag();
			}
		}

		// Update display
		UpdateSlots();
	}

	public void OpenShelf( Shelf shelf, PlayerInventory playerInventory )
	{
		Log.Info( $"ShelfUI.OpenShelf called - Shelf: {shelf?.ShelfName}, Player: {playerInventory != null}, Currently Open: {isOpen}" );
		
		if ( shelf == null || playerInventory == null )
		{
			Log.Warning( "ShelfUI: Cannot open - shelf or playerInventory is null" );
			return;
		}

		// If already open, close first to reset state
		if ( isOpen )
		{
			Log.Info( "ShelfUI: Shelf already open, closing first" );
			CloseShelf();
		}

		currentShelf = shelf;
		currentPlayerInventory = playerInventory;
		isOpen = true;

		titleLabel.Text = shelf.ShelfName.ToUpper();
		Log.Info( $"ShelfUI: Creating {shelf.SlotCount} shelf slots" );

		// Create shelf slot panels
		shelfSlotsPanel.DeleteChildren();
		shelfSlotPanels = new Panel[shelf.SlotCount];
		for ( int i = 0; i < shelf.SlotCount; i++ )
		{
			shelfSlotPanels[i] = CreateSlotPanel( shelfSlotsPanel, i );
		}

		mainPanel.Style.Display = DisplayMode.Flex;
		dimOverlay.Style.Display = DisplayMode.Flex;
		discardBox.Style.Display = DisplayMode.Flex; // Show discard box
		Panel.Style.PointerEvents = PointerEvents.All; // Enable root interaction

		// Hide HUD slot numbers
		var playerHud = Scene.GetAllComponents<PlayerHUD>().FirstOrDefault();
		if ( playerHud != null )
		{
			playerHud.SetSlotNumbersVisible( false );
			playerHud.RefreshHUDLayer(); // Rebuild HUD on top
		}

		Log.Info( $"ShelfUI: Opened shelf '{shelf.ShelfName}' with {shelf.SlotCount} slots - Display set to Flex" );
	}

	public void CloseShelf()
	{
		if ( !isOpen )
		{
			Log.Info( "ShelfUI: CloseShelf called but already closed" );
			return;
		}

		Log.Info( "ShelfUI: Closing shelf" );
		CancelDrag();
		isOpen = false;
		currentShelf = null;
		currentPlayerInventory = null;
		mainPanel.Style.Display = DisplayMode.None;
		dimOverlay.Style.Display = DisplayMode.None;
		discardBox.Style.Display = DisplayMode.None; // Hide discard box
		Panel.Style.PointerEvents = PointerEvents.None; // Disable root interaction

		// Show HUD slot numbers again
		var playerHud = Scene.GetAllComponents<PlayerHUD>().FirstOrDefault();
		if ( playerHud != null )
		{
			playerHud.SetSlotNumbersVisible( true );
			playerHud.RefreshHUDLayer(); // Rebuild HUD on top
		}

		Log.Info( "ShelfUI: Shelf closed" );
	}

	private Panel CreateSlotPanel( Panel parent, int slotIndex )
	{
		var slot = new Panel();
		slot.Parent = parent;
		slot.AddClass( "shelf-slot" );
		slot.Style.Width = Length.Pixels( 70 );
		slot.Style.Height = Length.Pixels( 70 );
		slot.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		slot.Style.BorderWidth = 2;
		slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
		slot.Style.Display = DisplayMode.Flex;
		slot.Style.AlignItems = Align.Center;
		slot.Style.JustifyContent = Justify.Center;
		slot.Style.Position = PositionMode.Relative;
		slot.Style.FlexDirection = FlexDirection.Column;
		slot.Style.MarginLeft = Length.Pixels( 5 );
		slot.Style.MarginRight = Length.Pixels( 5 );
		slot.Style.MarginBottom = Length.Pixels( 5 );
		slot.Style.MarginTop = Length.Pixels( 5 );

		// Add drag handlers
		slot.AddEventListener( "onmousedown", ( PanelEvent e ) =>
		{
			var shelfSlot = currentShelf.Slots[slotIndex];
			if ( !shelfSlot.IsEmpty )
			{
				StartDrag( slotIndex, true, shelfSlot );
			}
			e.StopPropagation();
		} );
		
		slot.AddEventListener( "onmouseup", ( PanelEvent e ) =>
		{
			if ( isDragging )
			{
				EndDrag( slotIndex, true );
			}
			e.StopPropagation();
		} );
		
		slot.AddEventListener( "oncontextmenu", ( PanelEvent e ) =>
		{
			if ( !isDragging )
			{
				OnSlotRightClick( slotIndex );
			}
			e.StopPropagation();
		} );

		// Hover effect
		slot.AddEventListener( "onmouseover", ( PanelEvent e ) =>
		{
			slot.Style.BorderColor = Color.FromRgba( 0x3399FFff );
			slot.Style.BorderWidth = 3;
		} );

		slot.AddEventListener( "onmouseout", ( PanelEvent e ) =>
		{
			slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
			slot.Style.BorderWidth = 2;
		} );

		return slot;
	}

	private void UpdateSlots()
	{
		if ( currentShelf == null ) return;

		// Update shelf slots
		for ( int i = 0; i < currentShelf.SlotCount; i++ )
		{
			if ( shelfSlotPanels[i] == null ) continue;

			var slot = currentShelf.Slots[i];
			UpdateSlotDisplay( shelfSlotPanels[i], slot, i );
		}
	}

	private void UpdateSlotDisplay( Panel slotPanel, InventorySlot slot, int slotNumber )
	{
		slotPanel.DeleteChildren();

		if ( slot.IsEmpty )
		{
			// Show slot number for empty slots
			var slotNum = new Label();
			slotNum.Parent = slotPanel;
			slotNum.Style.FontColor = Color.FromRgba( 0x666666ff );
			slotNum.Style.FontSize = Length.Pixels( 12 );
			slotNum.Style.FontWeight = 600;
			slotNum.Text = (slotNumber + 1).ToString();
			return;
		}

		// Item name
		var nameLabel = new Label();
		nameLabel.Parent = slotPanel;
		nameLabel.Style.FontColor = Color.White;
		nameLabel.Style.FontSize = Length.Pixels( 10 );
		nameLabel.Style.FontWeight = 600;
		nameLabel.Style.TextAlign = TextAlign.Center;
		nameLabel.Text = slot.ItemName.Length > 8 ? slot.ItemName.Substring( 0, 6 ) + ".." : slot.ItemName;

		// Quantity
		if ( slot.Quantity > 1 )
		{
			var qtyLabel = new Label();
			qtyLabel.Parent = slotPanel;
			qtyLabel.Style.FontColor = Color.White;
			qtyLabel.Style.FontSize = Length.Pixels( 12 );
			qtyLabel.Style.FontWeight = 700;
			qtyLabel.Text = slot.Quantity.ToString();
		}
	}

	private void OnSlotRightClick( int slotIndex )
	{
		Log.Info( $"ShelfUI: Right-clicked shelf slot {slotIndex}" );

		if ( currentPlayerInventory == null || currentShelf == null ) return;

		var shelfSlot = currentShelf.Slots[slotIndex];
		if ( shelfSlot.IsEmpty ) return;

		int activeSlot = currentPlayerInventory.ActiveSlot;
		var playerSlot = currentPlayerInventory.Slots[activeSlot];

		if ( playerSlot.IsEmpty )
		{
			// Take half from shelf
			int halfAmount = System.Math.Max( 1, shelfSlot.Quantity / 2 );
			
			playerSlot.ItemName = shelfSlot.ItemName;
			playerSlot.Quantity = halfAmount;
			playerSlot.ItemObject = shelfSlot.ItemObject;
			playerSlot.ItemEntity = shelfSlot.ItemEntity;

			shelfSlot.Quantity -= halfAmount;
			if ( shelfSlot.Quantity <= 0 )
			{
				shelfSlot.ItemName = "";
				shelfSlot.Quantity = 0;
				shelfSlot.ItemObject = null;
				shelfSlot.ItemEntity = null;
			}
			
			Log.Info( $"Took {halfAmount}x {playerSlot.ItemName} from shelf to player inventory" );
		}
	}

	private void StartDrag( int slotIndex, bool fromShelf, InventorySlot slot )
	{
		if ( slot.IsEmpty ) return;
		
		Log.Info( $"ShelfUI: Starting drag from {(fromShelf ? "shelf" : "player inventory")} slot {slotIndex}" );
		
		isDragging = true;
		dragSourceSlot = slotIndex;
		dragFromShelf = fromShelf;
		
		// Show ghost panel
		dragGhostPanel.Style.Display = DisplayMode.Flex;
		dragGhostPanel.DeleteChildren();
		
		// Add item info to ghost
		var nameLabel = new Label();
		nameLabel.Parent = dragGhostPanel;
		nameLabel.Style.FontColor = Color.White;
		nameLabel.Style.FontSize = Length.Pixels( 10 );
		nameLabel.Style.FontWeight = 600;
		nameLabel.Style.TextAlign = TextAlign.Center;
		nameLabel.Text = slot.ItemName.Length > 8 ? slot.ItemName.Substring( 0, 6 ) + ".." : slot.ItemName;
		
		if ( slot.Quantity > 1 )
		{
			var qtyLabel = new Label();
			qtyLabel.Parent = dragGhostPanel;
			qtyLabel.Style.FontColor = Color.White;
			qtyLabel.Style.FontSize = Length.Pixels( 12 );
			qtyLabel.Style.FontWeight = 700;
			qtyLabel.Text = slot.Quantity.ToString();
		}
	}

	private void EndDrag( int targetSlot, bool toShelf )
	{
		if ( !isDragging ) return;
		
		Log.Info( $"ShelfUI: Ending drag at {(toShelf ? "shelf" : "player inventory")} slot {targetSlot}" );
		
		// Don't do anything if dropping on same slot
		if ( dragSourceSlot == targetSlot && dragFromShelf == toShelf )
		{
			Log.Info( "Dropped on same slot, cancelling" );
			CancelDrag();
			return;
		}
		
		// Perform the item transfer
		if ( dragFromShelf && !toShelf )
		{
			// From shelf to player inventory
			TransferShelfToPlayer( dragSourceSlot, targetSlot );
		}
		else if ( !dragFromShelf && toShelf )
		{
			// From player inventory to shelf
			TransferPlayerToShelf( dragSourceSlot, targetSlot );
		}
		else if ( dragFromShelf && toShelf )
		{
			// From shelf to shelf (reorder)
			SwapShelfSlots( dragSourceSlot, targetSlot );
		}
		else if ( !dragFromShelf && !toShelf )
		{
			// From player inventory to player inventory (reorder)
			SwapPlayerSlots( dragSourceSlot, targetSlot );
		}
		
		CancelDrag();
	}

	private void CancelDrag()
	{
		if ( !isDragging ) return;
		
		Log.Info( "ShelfUI: Cancelling drag" );
		isDragging = false;
		dragSourceSlot = -1;
		dragFromShelf = false;
		dragGhostPanel.Style.Display = DisplayMode.None;
		dragGhostPanel.DeleteChildren();
	}

	private void TransferPlayerToShelf( int playerSlot, int shelfSlot )
	{
		var fromSlot = currentPlayerInventory.Slots[playerSlot];
		var toSlot = currentShelf.Slots[shelfSlot];
		
		if ( fromSlot.IsEmpty ) return;
		
		if ( toSlot.IsEmpty )
		{
			// Move to empty slot
			toSlot.ItemName = fromSlot.ItemName;
			toSlot.Quantity = fromSlot.Quantity;
			toSlot.ItemObject = fromSlot.ItemObject;
			toSlot.ItemEntity = fromSlot.ItemEntity;
			
			fromSlot.ItemName = "";
			fromSlot.Quantity = 0;
			fromSlot.ItemObject = null;
			fromSlot.ItemEntity = null;
		}
		else if ( toSlot.ItemName == fromSlot.ItemName )
		{
			// Stack items
			int maxStack = fromSlot.ItemEntity?.MaxStackSize ?? 999;
			int spaceLeft = maxStack - toSlot.Quantity;
			int toMove = System.Math.Min( fromSlot.Quantity, spaceLeft );
			
			if ( toMove > 0 )
			{
				toSlot.Quantity += toMove;
				fromSlot.Quantity -= toMove;
				
				if ( fromSlot.Quantity <= 0 )
				{
					fromSlot.ItemName = "";
					fromSlot.ItemObject = null;
					fromSlot.ItemEntity = null;
				}
			}
		}
	}

	private void TransferShelfToPlayer( int shelfSlot, int playerSlot )
	{
		var fromSlot = currentShelf.Slots[shelfSlot];
		var toSlot = currentPlayerInventory.Slots[playerSlot];
		
		if ( fromSlot.IsEmpty ) return;
		
		if ( toSlot.IsEmpty )
		{
			toSlot.ItemName = fromSlot.ItemName;
			toSlot.Quantity = fromSlot.Quantity;
			toSlot.ItemObject = fromSlot.ItemObject;
			toSlot.ItemEntity = fromSlot.ItemEntity;
			
			fromSlot.ItemName = "";
			fromSlot.Quantity = 0;
			fromSlot.ItemObject = null;
			fromSlot.ItemEntity = null;
		}
		else if ( toSlot.ItemName == fromSlot.ItemName )
		{
			int maxStack = fromSlot.ItemEntity?.MaxStackSize ?? 999;
			int spaceLeft = maxStack - toSlot.Quantity;
			int toMove = System.Math.Min( fromSlot.Quantity, spaceLeft );
			
			if ( toMove > 0 )
			{
				toSlot.Quantity += toMove;
				fromSlot.Quantity -= toMove;
				
				if ( fromSlot.Quantity <= 0 )
				{
					fromSlot.ItemName = "";
					fromSlot.Quantity = 0;
					fromSlot.ItemObject = null;
					fromSlot.ItemEntity = null;
				}
			}
		}
	}

	private void SwapShelfSlots( int slot1, int slot2 )
	{
		var temp = new InventorySlot
		{
			ItemName = currentShelf.Slots[slot1].ItemName,
			Quantity = currentShelf.Slots[slot1].Quantity,
			ItemObject = currentShelf.Slots[slot1].ItemObject,
			ItemEntity = currentShelf.Slots[slot1].ItemEntity
		};
		
		currentShelf.Slots[slot1].ItemName = currentShelf.Slots[slot2].ItemName;
		currentShelf.Slots[slot1].Quantity = currentShelf.Slots[slot2].Quantity;
		currentShelf.Slots[slot1].ItemObject = currentShelf.Slots[slot2].ItemObject;
		currentShelf.Slots[slot1].ItemEntity = currentShelf.Slots[slot2].ItemEntity;
		
		currentShelf.Slots[slot2].ItemName = temp.ItemName;
		currentShelf.Slots[slot2].Quantity = temp.Quantity;
		currentShelf.Slots[slot2].ItemObject = temp.ItemObject;
		currentShelf.Slots[slot2].ItemEntity = temp.ItemEntity;
	}

	private void SwapPlayerSlots( int slot1, int slot2 )
	{
	var temp = new InventorySlot
	{
		ItemName = currentPlayerInventory.Slots[slot1].ItemName,
		Quantity = currentPlayerInventory.Slots[slot1].Quantity,
		ItemObject = currentPlayerInventory.Slots[slot1].ItemObject,
		ItemEntity = currentPlayerInventory.Slots[slot1].ItemEntity
	};
	
	currentPlayerInventory.Slots[slot1].ItemName = currentPlayerInventory.Slots[slot2].ItemName;
	currentPlayerInventory.Slots[slot1].Quantity = currentPlayerInventory.Slots[slot2].Quantity;
	currentPlayerInventory.Slots[slot1].ItemObject = currentPlayerInventory.Slots[slot2].ItemObject;
	currentPlayerInventory.Slots[slot1].ItemEntity = currentPlayerInventory.Slots[slot2].ItemEntity;
	
	currentPlayerInventory.Slots[slot2].ItemName = temp.ItemName;
	currentPlayerInventory.Slots[slot2].Quantity = temp.Quantity;
	currentPlayerInventory.Slots[slot2].ItemObject = temp.ItemObject;
	currentPlayerInventory.Slots[slot2].ItemEntity = temp.ItemEntity;
}

public void StartDragFromHUD( int playerSlotIndex )
{
	if ( currentPlayerInventory == null ) return;
	
	var slot = currentPlayerInventory.Slots[playerSlotIndex];
	if ( slot.IsEmpty ) return;
	
	StartDrag( playerSlotIndex, false, slot );
}

public void EndDragToHUD( int playerSlotIndex )
{
	if ( !isDragging ) return;
	
	EndDrag( playerSlotIndex, false );
}

private void DiscardDraggedItem()
{
	if ( !isDragging ) return;
	
	Log.Info( $"ShelfUI: Discarding item from {(dragFromShelf ? "shelf" : "player inventory")} slot {dragSourceSlot}" );
	
	if ( dragFromShelf )
	{
		// Discard from shelf
		var slot = currentShelf.Slots[dragSourceSlot];
		
		// Destroy the item entity if it exists
		if ( slot.ItemEntity != null && slot.ItemEntity.GameObject != null )
		{
			slot.ItemEntity.GameObject.Destroy();
		}
		
		// Clear the slot
		slot.ItemName = "";
		slot.Quantity = 0;
		slot.ItemObject = null;
		slot.ItemEntity = null;
	}
	else
	{
		// Discard from player inventory
		var slot = currentPlayerInventory.Slots[dragSourceSlot];
		
		// Destroy the item entity if it exists
		if ( slot.ItemEntity != null && slot.ItemEntity.GameObject != null )
		{
			slot.ItemEntity.GameObject.Destroy();
		}
		
		// Clear the slot
		slot.ItemName = "";
		slot.Quantity = 0;
		slot.ItemObject = null;
		slot.ItemEntity = null;
	}
	
	CancelDrag();
}
}
