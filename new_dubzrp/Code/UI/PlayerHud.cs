using System;
using Sandbox;
using Sandbox.UI;

public sealed class PlayerHUD : PanelComponent
{
	private Label healthLabel;
	private Label bankLabel;
	private Label cashTitleLabel;
	private Label cashAmountLabel;

	private Panel[] inventorySlots = new Panel[10];
	private Label[] slotKeyLabels = new Label[10];
	private Label[] slotQtyLabels = new Label[10];
	private Label[] slotNameLabels = new Label[10]; // Item name labels
	private Panel[] slotIconPanels = new Panel[10]; // Icon/model display panels

	private Panel centerGroup;
	private Panel hudRow;
	private Panel moneyBox;
	private Panel healthBox;
	
	// Compass
	private Panel compassPanel;
	private Label compassLabel;
	
	// Cash drop UI
	private Panel dropCashPanel;
	private Label dropAmountLabel;
	private int dropAmount = 0;
	public bool ShowingDropUI { get; private set; } = false;

	// Split item UI
	private Panel splitItemPanel;
	private Label splitAmountLabel;
	private int splitAmount = 1;
	public bool ShowingSplitUI { get; private set; } = false;
	private int splitSlot = -1;

	// Item name display
	private Label itemNameLabel;
	private TimeSince timeSinceItemChanged = 0;
	private bool isShowingItemName = false;
	private string currentDisplayedItem = "";
	private const float ItemNameFadeInTime = 0.15f;
	private const float ItemNameDisplayTime = 2.5f;
	private const float ItemNameFadeOutTime = 0.3f;

	// Change detection
	private int lastHealth = -1;
	private long lastCash = -1;
	private long lastBank = -1;
	private int lastActiveSlot = -1;

	protected override void OnTreeFirstBuilt()
	{
		base.OnTreeFirstBuilt();
		
		if ( Panel == null )
		{
			Log.Error( "PlayerHUD: Panel is null!" );
			return;
		}

		Log.Info( "PlayerHUD: Building HUD..." );
		BuildHUD();
		Log.Info( "PlayerHUD: Build complete!" );
	}

	private Player GetLocalPlayer()
	{
		// Prefer a player owned by the local connection; fall back to non-networked for singleplayer/editor
		var players = Scene.GetAllComponents<Player>();
		var owned = players.FirstOrDefault( p => p.GameObject?.Network?.Owner == Connection.Local );
		if ( owned != null ) return owned;

		return players.FirstOrDefault( p => p.GameObject?.Network?.Owner == null );
	}

	private void BuildHUD()
	{
		var root = Panel;
		root.Style.Position = PositionMode.Absolute;
		root.Style.Width = Length.Percent( 100 );
		root.Style.Height = Length.Percent( 100 );
		root.Style.PointerEvents = PointerEvents.None;
		root.Style.ZIndex = 200; // Above ShelfUI overlay
		root.StyleSheet.Load( "/UI/PlayerHUD.scss" );

		// Bottom center container
		centerGroup = new Panel();
		centerGroup.Parent = root;
		centerGroup.Style.Position = PositionMode.Absolute;
		centerGroup.Style.Bottom = Length.Pixels( 30 );
		centerGroup.Style.Width = Length.Percent( 100 );
		centerGroup.Style.Display = DisplayMode.Flex;
		centerGroup.Style.FlexDirection = FlexDirection.Row;
		centerGroup.Style.JustifyContent = Justify.Center;
		centerGroup.Style.AlignItems = Align.Center;
		centerGroup.Style.ZIndex = 200; // Above ShelfUI overlay

		// Main HUD row
		hudRow = new Panel();
		hudRow.Parent = centerGroup;
		hudRow.AddClass( "hud-row" );
		hudRow.Style.Display = DisplayMode.Flex;
		hudRow.Style.FlexDirection = FlexDirection.Row;
		hudRow.Style.AlignItems = Align.Center;
		hudRow.Style.BackgroundColor = Color.FromRgba( 0x1E1E1EB3 );
		hudRow.Style.Padding = Length.Pixels( 12 );

		// Health
		healthBox = new Panel();
		healthBox.Parent = hudRow;
		healthBox.AddClass( "stat-box" );
		healthBox.Style.Width = Length.Pixels( 64 );
		healthBox.Style.Height = Length.Pixels( 64 );
		healthBox.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		healthBox.Style.BorderWidth = 2;
		healthBox.Style.BorderColor = Color.FromRgba( 0xCC3333ff );
		healthBox.Style.Display = DisplayMode.Flex;
		healthBox.Style.AlignItems = Align.Center;
		healthBox.Style.JustifyContent = Justify.Center;
		healthBox.Style.MarginRight = Length.Pixels( 12 );
	
		healthLabel = new Label();
		healthLabel.Parent = healthBox;
		healthLabel.Style.FontColor = Color.FromRgba( 0xCC3333ff );
		healthLabel.Style.FontSize = Length.Pixels( 18 );
		healthLabel.Style.FontWeight = 700;
		healthLabel.Text = "100";

		// Separator
		var sep1 = new Panel();
		sep1.Parent = hudRow;
		sep1.Style.Width = Length.Pixels( 2 );
		sep1.Style.Height = Length.Pixels( 40 );
		sep1.Style.BackgroundColor = Color.FromRgba( 0x666666ff );
		sep1.Style.MarginLeft = Length.Pixels( 12 );
		sep1.Style.MarginRight = Length.Pixels( 12 );

		// Inventory
		for ( int i = 0; i < 10; i++ )
		{
			// Add separator before the cash slot (slot 9)
			if ( i == 9 )
			{
				var sepBeforeCash = new Panel();
				sepBeforeCash.Parent = hudRow;
				sepBeforeCash.Style.Width = Length.Pixels( 2 );
				sepBeforeCash.Style.Height = Length.Pixels( 40 );
				sepBeforeCash.Style.BackgroundColor = Color.FromRgba( 0x666666ff );
				sepBeforeCash.Style.MarginLeft = Length.Pixels( 12 );
				sepBeforeCash.Style.MarginRight = Length.Pixels( 12 );
			}

			int displayNum = (i + 1) % 10;

			var slot = new Panel();
			slot.Parent = hudRow;
			slot.AddClass( "inventory-slot" );
			slot.Style.Width = Length.Pixels( 64 );
			slot.Style.Height = Length.Pixels( 64 );
			slot.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
			slot.Style.BorderWidth = 2;
			slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
			// First slot gets left margin to match separator spacing
			slot.Style.MarginLeft = (i == 0) ? Length.Pixels( 12 ) : Length.Pixels( 6 );
			slot.Style.MarginRight = Length.Pixels( 6 );
			slot.Style.Display = DisplayMode.Flex;		slot.Style.AlignItems = Align.Center;			slot.Style.AlignItems = Align.Center;
			slot.Style.JustifyContent = Justify.Center;
			slot.Style.Position = PositionMode.Relative;
			inventorySlots[i] = slot;

			// Add hover effect
			int slotIndex = i;
			slot.AddEventListener( "onmouseover", ( PanelEvent e ) =>
			{
				slot.Style.BorderColor = Color.FromRgba( 0x3399FFff );
				slot.Style.BorderWidth = 3;
			} );

			slot.AddEventListener( "onmouseout", ( PanelEvent e ) =>
			{
				// Restore original border color based on active slot
				if ( slotIndex == lastActiveSlot )
				{
					slot.Style.BorderColor = Color.FromRgba( 0x3399FFff );
				}
				else
				{
					slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
				}
				slot.Style.BorderWidth = 2;
			} );

			// Add drag handlers for when shelf is open
			slot.AddEventListener( "onmousedown", ( PanelEvent e ) =>
			{
				var shelfUI = Scene.GetAllComponents<ShelfUI>().FirstOrDefault();
				if ( shelfUI != null && shelfUI.IsOpen )
				{
					shelfUI.StartDragFromHUD( slotIndex );
					e.StopPropagation();
				}
			} );

			slot.AddEventListener( "onmouseup", ( PanelEvent e ) =>
			{
				var shelfUI = Scene.GetAllComponents<ShelfUI>().FirstOrDefault();
				if ( shelfUI != null && shelfUI.IsOpen && shelfUI.IsDragging )
				{
					shelfUI.EndDragToHUD( slotIndex );
					e.StopPropagation();
				}
			} );

			// Icon/model display panel (center)
			var iconPanel = new Panel();
			iconPanel.Parent = slot;
			iconPanel.Style.Width = Length.Percent( 80 );
			iconPanel.Style.Height = Length.Percent( 80 );
			iconPanel.Style.BackgroundColor = Color.Transparent;
			iconPanel.Style.Display = DisplayMode.Flex;
			iconPanel.Style.AlignItems = Align.Center;
			iconPanel.Style.JustifyContent = Justify.Center;
			slotIconPanels[i] = iconPanel;

			var key = new Label();
			key.Parent = slot;
			key.Style.Position = PositionMode.Absolute;
			key.Style.Top = Length.Pixels( 2 );
			key.Style.Left = Length.Pixels( 4 );
			key.Style.FontSize = Length.Pixels( 12 );
			key.Style.FontColor = Color.FromRgba( 0x999999ff );
			key.Text = displayNum.ToString();
		// Hide key label for cash slot (slot 9)
		if ( i == 9 )
		{
			key.Style.Opacity = 0;
		}
		slotKeyLabels[i] = key;

		// Item name label (center, hidden by default)
		var nameLabel = new Label();
		nameLabel.Parent = slot;
		nameLabel.Style.Position = PositionMode.Absolute;
		nameLabel.Style.Top = Length.Percent( 50 );
		nameLabel.Style.Left = Length.Percent( 50 );		nameLabel.Style.MarginLeft = Length.Pixels( -25 );
		nameLabel.Style.MarginTop = Length.Pixels( -5 );
		nameLabel.Style.FontSize = Length.Pixels( 10 );
		nameLabel.Style.FontColor = Color.White;
		nameLabel.Style.FontWeight = 600;
		nameLabel.Style.TextShadow = new ShadowList
		{
			new Shadow
			{
				Blur = 2,
				Color = Color.Black,
				OffsetX = 1,
				OffsetY = 1				}
			};
			nameLabel.Text = "";
			slotNameLabels[i] = nameLabel;

			var qty = new Label();
			qty.Parent = slot;
			qty.Style.Position = PositionMode.Absolute;
			qty.Style.Bottom = Length.Pixels( 2 );
			qty.Style.Right = Length.Pixels( 4 );
			qty.Style.FontSize = Length.Pixels( 12 );
			qty.Style.FontColor = Color.White;
			qty.Style.FontWeight = 700;
			qty.Style.TextShadow = new ShadowList
			{
				new Shadow
				{
					Blur = 2,
					Color = Color.Black,
					OffsetX = 1,
					OffsetY = 1
				}
			};
			qty.Text = "";
			slotQtyLabels[i] = qty;
		}

		// Money (stat-style boxes)
		moneyBox = new Panel();
		moneyBox.Parent = hudRow;
		moneyBox.AddClass( "money-box" );
		moneyBox.Style.Display = DisplayMode.Flex;
		moneyBox.Style.FlexDirection = FlexDirection.Row;
		moneyBox.Style.AlignItems = Align.Center;
	moneyBox.Style.MarginLeft = Length.Pixels( 12 );

	var bankBox = new Panel();
	bankBox.Parent = moneyBox;
	bankBox.AddClass( "stat-box" );
	bankBox.Style.Width = Length.Pixels( 64 );
	bankBox.Style.Height = Length.Pixels( 64 );
	bankBox.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		bankBox.Style.BorderWidth = 2;
		bankBox.Style.BorderColor = Color.FromRgba( 0x3399FFff );
		bankBox.Style.Display = DisplayMode.Flex;
		bankBox.Style.AlignItems = Align.Center;
		bankBox.Style.JustifyContent = Justify.Center;
		bankBox.Style.FlexDirection = FlexDirection.Column;

		var bankTitle = new Label();
		bankTitle.Parent = bankBox;
		bankTitle.Style.FontColor = Color.FromRgba( 0x3399FFff );
		bankTitle.Style.FontSize = Length.Pixels( 10 );
		bankTitle.Style.FontWeight = 700;
		bankTitle.Text = "ATM";

		bankLabel = new Label();
		bankLabel.Parent = bankBox;
		bankLabel.Style.FontColor = Color.FromRgba( 0x3399FFff );
		bankLabel.Style.FontSize = Length.Pixels( 14 );
		bankLabel.Style.FontWeight = 700;
		bankLabel.Text = "$0";

		// Crosshair
		var crosshair = new Panel();
		crosshair.Parent = root;
		crosshair.AddClass( "crosshair" );
		crosshair.Style.Position = PositionMode.Absolute;
		crosshair.Style.Top = Length.Percent( 50 );
		crosshair.Style.Left = Length.Percent( 50 );
		crosshair.Style.Width = Length.Pixels( 4 );
		crosshair.Style.Height = Length.Pixels( 4 );
		crosshair.Style.MarginLeft = Length.Pixels( -2 );
		crosshair.Style.MarginTop = Length.Pixels( -2 );
		crosshair.Style.BackgroundColor = Color.White;
		
		// Compass at top
		compassPanel = new Panel();
		compassPanel.Parent = root;
		compassPanel.AddClass( "compass-panel" );
		compassPanel.Style.Position = PositionMode.Absolute;
		compassPanel.Style.Top = Length.Pixels( 25 );
		compassPanel.Style.Left = Length.Percent( 50 );
		compassPanel.Style.Width = Length.Pixels( 500 );
		compassPanel.Style.Height = Length.Pixels( 36 );
		compassPanel.Style.MarginLeft = Length.Pixels( -250 );
		compassPanel.Style.BackgroundColor = Color.FromRgba( 0x1E1E1EB3 );
		compassPanel.Style.Padding = Length.Pixels( 0 );
		compassPanel.Style.Display = DisplayMode.Flex;
		compassPanel.Style.JustifyContent = Justify.Center;
		compassPanel.Style.AlignItems = Align.Center;
		
		compassLabel = new Label();
		compassLabel.Parent = compassPanel;
		compassLabel.Style.FontColor = Color.White;
		compassLabel.Style.FontSize = Length.Pixels( 22 );
		compassLabel.Style.FontWeight = 700;
		compassLabel.Style.FontFamily = "monospace";
		compassLabel.Style.TextAlign = TextAlign.Center;
		compassLabel.Style.LetterSpacing = Length.Pixels( 4 );
		var centerIndicator = new Panel();
		centerIndicator.Parent = compassPanel;
		centerIndicator.Style.Position = PositionMode.Absolute;
		centerIndicator.Style.Left = Length.Percent( 50 );
		centerIndicator.Style.Top = Length.Pixels( 0 );
		centerIndicator.Style.Width = Length.Pixels( 2 );
		centerIndicator.Style.Height = Length.Percent( 100 );
		centerIndicator.Style.MarginLeft = Length.Pixels( -1f );
		centerIndicator.Style.BackgroundColor = Color.FromRgba( 0xFF6666FF );
		centerIndicator.Style.PointerEvents = PointerEvents.None;
		
		// Cash drop amount UI (hidden by default)
		dropCashPanel = new Panel();
		dropCashPanel.Parent = root;
		dropCashPanel.AddClass( "cash-drop-panel" );
		dropCashPanel.Style.Position = PositionMode.Absolute;
		dropCashPanel.Style.Bottom = Length.Pixels( 120 ); // Above the HUD
		dropCashPanel.Style.Left = Length.Percent( 50 );
		dropCashPanel.Style.Width = Length.Pixels( 300 );
		dropCashPanel.Style.Height = Length.Pixels( 80 );
		dropCashPanel.Style.MarginLeft = Length.Pixels( -150 );
		dropCashPanel.Style.BackgroundColor = Color.FromRgba( 0x0A0A0ADD );
		dropCashPanel.Style.BorderWidth = 2;
		dropCashPanel.Style.BorderColor = Color.FromRgba( 0x2ECC71ff );
		dropCashPanel.Style.Display = DisplayMode.None; // Hidden by default
		dropCashPanel.Style.FlexDirection = FlexDirection.Column;
		dropCashPanel.Style.AlignItems = Align.Center;
		dropCashPanel.Style.JustifyContent = Justify.Center;
		dropCashPanel.Style.Padding = Length.Pixels( 10 );
		
		var dropTitle = new Label();
		dropTitle.Parent = dropCashPanel;
		dropTitle.Style.FontColor = Color.FromRgba( 0x2ECC71ff );
		dropTitle.Style.FontSize = Length.Pixels( 14 );
		dropTitle.Style.FontWeight = 700;
		dropTitle.Style.MarginBottom = Length.Pixels( 8 );
		dropTitle.Text = "DROP CASH AMOUNT";
		
		dropAmountLabel = new Label();
		dropAmountLabel.Parent = dropCashPanel;
		dropAmountLabel.Style.FontColor = Color.White;
		dropAmountLabel.Style.FontSize = Length.Pixels( 24 );
		dropAmountLabel.Style.FontWeight = 700;
		dropAmountLabel.Text = "$0";
		
		var dropHint = new Label();
		dropHint.Parent = dropCashPanel;
		dropHint.Style.FontColor = Color.FromRgba( 0xAAAAAAFF );
		dropHint.Style.FontSize = Length.Pixels( 11 );
		dropHint.Style.MarginTop = Length.Pixels( 8 );
		dropHint.Text = "Scroll: Adjust | Enter: Confirm | ESC: Cancel";
		
		// Split item UI (similar to drop cash UI)
		splitItemPanel = new Panel();
		splitItemPanel.Parent = root;
		splitItemPanel.AddClass( "drop-cash-panel" );
		splitItemPanel.Style.Position = PositionMode.Absolute;
		splitItemPanel.Style.Bottom = Length.Pixels( 120 );
		splitItemPanel.Style.Left = Length.Percent( 50 );
		splitItemPanel.Style.Width = Length.Pixels( 300 );
		splitItemPanel.Style.Height = Length.Pixels( 80 );
		splitItemPanel.Style.MarginLeft = Length.Pixels( -150 );
		splitItemPanel.Style.BackgroundColor = Color.FromRgba( 0x1E1E1EEE );
		splitItemPanel.Style.BorderWidth = 2;
		splitItemPanel.Style.BorderColor = Color.FromRgba( 0x3399FFff );
		splitItemPanel.Style.Display = DisplayMode.None;
		splitItemPanel.Style.FlexDirection = FlexDirection.Column;
		splitItemPanel.Style.AlignItems = Align.Center;
		splitItemPanel.Style.JustifyContent = Justify.Center;
		splitItemPanel.Style.Padding = Length.Pixels( 10 );
		
		var splitTitle = new Label();
		splitTitle.Parent = splitItemPanel;
		splitTitle.Style.FontColor = Color.FromRgba( 0x3399FFff );
		splitTitle.Style.FontSize = Length.Pixels( 14 );
		splitTitle.Style.FontWeight = 700;
		splitTitle.Style.MarginBottom = Length.Pixels( 8 );
		splitTitle.Text = "SPLIT STACK";
		
		splitAmountLabel = new Label();
		splitAmountLabel.Parent = splitItemPanel;
		splitAmountLabel.Style.FontColor = Color.White;
		splitAmountLabel.Style.FontSize = Length.Pixels( 24 );
		splitAmountLabel.Style.FontWeight = 700;
		splitAmountLabel.Text = "1";
		
		var splitHint = new Label();
		splitHint.Parent = splitItemPanel;
		splitHint.Style.FontColor = Color.FromRgba( 0xAAAAAAFF );
		splitHint.Style.FontSize = Length.Pixels( 11 );
		splitHint.Style.MarginTop = Length.Pixels( 8 );
		splitHint.Text = "Scroll: Adjust | Enter: Confirm | ESC: Cancel";
		
		// Item name display above slots
		itemNameLabel = new Label();
		itemNameLabel.Parent = root;
		itemNameLabel.Style.Position = PositionMode.Absolute;
		itemNameLabel.Style.Bottom = Length.Pixels( 140 ); // Above the HUD
		itemNameLabel.Style.Left = Length.Percent( 50 );
		itemNameLabel.Style.MarginLeft = Length.Pixels( -150 );
		itemNameLabel.Style.Width = Length.Pixels( 300 );
		itemNameLabel.Style.TextAlign = TextAlign.Center;
		itemNameLabel.Style.FontSize = Length.Pixels( 18 );
		itemNameLabel.Style.FontWeight = 700;
		itemNameLabel.Style.TextShadow = new ShadowList
		{
			new Shadow
			{
				Color = Color.Black,
				Blur = 4,
				OffsetX = 0,
				OffsetY = 0
			}
		};
		itemNameLabel.Style.Opacity = 0;
		itemNameLabel.Text = "";
		
		Log.Info( "PlayerHUD: Build complete!" );
	}
	
	protected override void OnUpdate()
	{
		base.OnUpdate();
		
		// Handle cash drop UI input
		if ( ShowingDropUI )
		{
			HandleDropCashInput();
		}
		// Handle split item UI input
		else if ( ShowingSplitUI )
		{
			HandleSplitItemInput();
		}
		
		if ( Panel == null || hudRow == null ) return;

		var localPlayer = GetLocalPlayer();
		if ( localPlayer == null )
		{
			// Log every 60 frames to avoid spam
			if ( Time.Now % 1.0f < 0.016f )
			{
				Log.Warning( "PlayerHUD: No local player found" );
			}
			return;
		}

		try
		{
			var player = localPlayer;
			var wallet = localPlayer.GameObject?.Components?.Get<Wallet>();
			var inventory = localPlayer.GameObject?.Components?.Get<PlayerInventory>();

			// Player stats
			if ( player != null && healthLabel != null )
			{
				if ( player.Health != lastHealth )
				{
					lastHealth = player.Health;
				}
				healthLabel.Text = $"{player.Health}";
			}

			// Money
			if ( wallet != null && bankLabel != null )
			{
				if ( wallet.Money != lastCash || wallet.ATMBalance != lastBank )
				{
					lastCash = wallet.Money;
					lastBank = wallet.ATMBalance;
				}

				bankLabel.Text = $"${wallet.ATMBalance}";
			}

			// Inventory
			if ( inventory != null )
			{
				if ( inventory.ActiveSlot != lastActiveSlot )
				{
					lastActiveSlot = inventory.ActiveSlot;
					
					// Trigger item name display
					var slot = inventory.Slots[inventory.ActiveSlot];
					string itemName = "";
					bool isCash = (inventory.ActiveSlot == 9);
					
					if ( isCash )
					{
						itemName = "Cash";
					}
					else if ( !string.IsNullOrEmpty( slot.ItemName ) )
					{
						itemName = slot.ItemName;
					}
					
					if ( !string.IsNullOrEmpty( itemName ) )
					{
						ShowItemName( itemName, isCash );
					}
				}
				
				// Update item name display fade
				UpdateItemNameDisplay();

				for ( int i = 0; i < 10; i++ )
				{
					if ( inventorySlots[i] == null ) continue;

					var slot = inventory.Slots[i];
					bool isEmpty = string.IsNullOrEmpty( slot.ItemName );
					bool isActive = (i == inventory.ActiveSlot);
					
					// Slot 0 (the "0" key slot) should display cash from wallet
					bool isCashSlot = (i == 9); // Slot index 9 = "0" key

					// Border color (cash slot gets green border)
					if ( isCashSlot )
					{
						inventorySlots[i].Style.BorderColor = isActive ? Color.FromRgba( 0x2ECC71ff ) : Color.FromRgba( 0x2ECC7188 );
						inventorySlots[i].Style.BorderWidth = isActive ? 3 : 2;
					}
					else if ( isActive )
					{
						inventorySlots[i].Style.BorderColor = Color.FromRgba( 0x3399FFff );
						inventorySlots[i].Style.BorderWidth = 3;
					}
					else
					{
						inventorySlots[i].Style.BorderColor = Color.FromRgba( 0x666666ff );
						inventorySlots[i].Style.BorderWidth = 2;
					}

					// Item name display
					if ( slotNameLabels[i] != null )
					{
						if ( isCashSlot && wallet != null )
						{
						// Create separate labels for cash title and amount (like ATM)
						if ( cashTitleLabel == null )
						{
							cashTitleLabel = new Label();
							cashTitleLabel.Parent = inventorySlots[i];
							cashTitleLabel.Style.Position = PositionMode.Absolute;
							cashTitleLabel.Style.Top = Length.Pixels( 18 );
						cashTitleLabel.Style.Width = Length.Percent( 100 );
							cashTitleLabel.Style.FontColor = Color.FromRgba( 0x2ECC71ff );
							cashTitleLabel.Style.FontSize = Length.Pixels( 10 );
							cashTitleLabel.Style.FontWeight = 700;
							cashTitleLabel.Style.TextAlign = TextAlign.Center;
							cashTitleLabel.Text = "CASH";
						}
						if ( cashAmountLabel == null )
						{
							cashAmountLabel = new Label();
							cashAmountLabel.Parent = inventorySlots[i];
							cashAmountLabel.Style.Position = PositionMode.Absolute;
							cashAmountLabel.Style.Top = Length.Pixels( 35 );
						cashAmountLabel.Style.Width = Length.Percent( 100 );
							cashAmountLabel.Style.FontColor = Color.FromRgba( 0x2ECC71ff );
							cashAmountLabel.Style.FontSize = Length.Pixels( 14 );
							cashAmountLabel.Style.FontWeight = 700;
							cashAmountLabel.Style.TextAlign = TextAlign.Center;
						}
						cashAmountLabel.Text = $"${wallet.Money}";
						slotNameLabels[i].Text = "";
							// Hide key label for cash slot
							if ( slotKeyLabels[i] != null )
							{
								slotKeyLabels[i].Style.Opacity = 0;
							}
						}
						else if ( isEmpty )
						{
							slotNameLabels[i].Text = "";
						}
						else
						{
							slotNameLabels[i].Text = slot.ItemName;
						}
					}

					// Icon/model display
					if ( slotIconPanels[i] != null )
					{
						// Clear previous content
						slotIconPanels[i].DeleteChildren();

					if ( isCashSlot )
					{
						// Don't show any icon for cash slot - text is centered already
						}
						else if ( !isEmpty && slot.ItemEntity != null )
						{
							// Try to display model or icon
							var entity = slot.ItemEntity;
							var itemObj = slot.ItemObject;
							
							// TODO: 3D model rendering in ScenePanel - API needs investigation
							// For now, use icon or colored box fallback
							
							// Option 1: Show icon texture if available
							if ( !string.IsNullOrEmpty( entity.IconPath ) )
							{
								var icon = new Image();
								icon.Parent = slotIconPanels[i];
								icon.Texture = Texture.Load( entity.IconPath );
								icon.Style.Width = Length.Percent( 100 );
								icon.Style.Height = Length.Percent( 100 );
							}
							// Option 2: Show a colored box representing the item type
							else
							{
								var box = new Panel();
								box.Parent = slotIconPanels[i];
								box.Style.Width = Length.Pixels( 32 );
								box.Style.Height = Length.Pixels( 32 );
								
								// Color based on item tags
								if ( entity.HasTag( "weapon" ) )
								{
									box.Style.BackgroundColor = Color.FromRgba( 0xFF6666AA );
								}
								else if ( entity.HasTag( "money" ) || entity.HasTag( "cash" ) )
								{
									box.Style.BackgroundColor = Color.FromRgba( 0x2ECC71AA );
								}
								else if ( entity.HasTag( "food" ) )
								{
									box.Style.BackgroundColor = Color.FromRgba( 0xFF9966AA );
								}
								else if ( entity.HasTag( "consumable" ) )
								{
									box.Style.BackgroundColor = Color.FromRgba( 0x66FF66AA );
								}
								else
								{
									box.Style.BackgroundColor = Color.FromRgba( 0x999999AA );
								}
							}
						}
					}

					// Quantity
					if ( slotQtyLabels[i] != null )
					{
						if ( isCashSlot )
						{
							// Don't show quantity for cash slot (amount is in name)
							slotQtyLabels[i].Text = "";
						}
						else if ( isEmpty || slot.Quantity <= 1 )
						{
							slotQtyLabels[i].Text = "";
						}
						else
						{
							slotQtyLabels[i].Text = slot.Quantity.ToString();
						}
					}
				}
			}

			// Update compass
			UpdateCompass( localPlayer );
		}
		catch ( System.Exception ex )
		{
			Log.Error( $"PlayerHUD.OnUpdate exception: {ex.Message}" );
		}
	}
	
	private void UpdateCompass( Player player )
	{
		if ( compassLabel == null ) return;
		
		var camera = Scene.Camera;
		if ( camera == null ) return;
		
		// Get camera yaw angle
		var angles = camera.WorldRotation.Angles();
		var yaw = angles.yaw;
		
		// Adjust so 0 degrees = North, 90 = East, 180 = South, 270 = West
		yaw = (-yaw + 360f) % 360f;
		
		// Create repeating compass string (N=0°, E=90°, S=180°, W=270°)
		string fullCompass = "N       |       NE       |       E       |       SE       |       S       |       SW       |       W       |       NW       |       N       |       NE       |       E       |       SE       |       S       |       SW       |       W       |       NW       |       N       |       NE       |       E       ";
		
		// Calculate position in string based on yaw
		// Each segment (e.g., "N       |       ") is 16 characters
		// 8 directions * 16 chars = 128 chars per 360 degrees
		var charsPerDegree = 128f / 360f;
		var charPos = (int)((yaw * charsPerDegree) + 0.5f); // Round instead of truncate
		
		// Offset to center the current direction in the display (80 char window)
		charPos = charPos - 40;
		if ( charPos < 0 ) charPos += fullCompass.Length;
		charPos = charPos % fullCompass.Length;
		
		// Extract window to display (80 chars - shows 5 directions centered)
		if ( charPos + 80 <= fullCompass.Length )
		{
			compassLabel.Text = fullCompass.Substring( charPos, 80 );
		}
		else
		{
			// Wrap around to beginning
			var firstPart = fullCompass.Substring( charPos );
			var secondPart = fullCompass.Substring( 0, 80 - firstPart.Length );
			compassLabel.Text = firstPart + secondPart;
		}
	}
	
	/// <summary>
	/// Show the drop cash UI
	/// </summary>
	public void ShowDropCashUI( int maxAmount )
	{
		if ( maxAmount <= 0 ) return;
		
		dropAmount = Math.Min( 1, maxAmount ); // Start at $1
		ShowingDropUI = true;
		dropCashPanel.Style.Display = DisplayMode.Flex;
		dropAmountLabel.Text = $"${dropAmount}";
	}
	
	/// <summary>
	/// Hide the drop cash UI
	/// </summary>
	public void HideDropCashUI()
	{
		ShowingDropUI = false;
		dropCashPanel.Style.Display = DisplayMode.None;
	}
	
	/// <summary>
	/// Handle input for cash drop UI
	/// </summary>
	private void HandleDropCashInput()
	{
		var localPlayer = GetLocalPlayer();
		if ( localPlayer == null ) return;
		
		var wallet = localPlayer.GameObject?.Components?.Get<Wallet>();
		if ( wallet == null || wallet.Money <= 0 )
		{
			HideDropCashUI();
			return;
		}
		
		int maxAmount = wallet.Money;
		
		// Scroll to adjust amount
		float scroll = Input.MouseWheel.y;
		if ( scroll != 0 )
		{
			// Adjust by 10% of max or $1, whichever is larger
			int increment = Math.Max( 1, maxAmount / 10 );
			dropAmount += (int)(scroll > 0 ? increment : -increment);
			dropAmount = Math.Clamp( dropAmount, 1, maxAmount );
			dropAmountLabel.Text = $"${dropAmount}";
		}
		
		// Enter to confirm
		if ( Input.Pressed( "attack1" ) || Input.Pressed( "use" ) )
		{
			var inventory = localPlayer.GameObject?.Components?.Get<PlayerInventory>();
			if ( inventory != null )
			{
				inventory.ConfirmDropCash( dropAmount );
			}
			HideDropCashUI();
		}
		
		// ESC to cancel
		if ( Input.Pressed( "menu" ) || Input.Pressed( "drop" ) )
		{
			HideDropCashUI();
		}
	}
	
	public void ShowSplitItemUI( int slot, int maxAmount )
	{
		if ( splitItemPanel == null ) return;
		
		splitSlot = slot;
		splitAmount = 1;
		splitAmountLabel.Text = splitAmount.ToString();
		splitItemPanel.Style.Display = DisplayMode.Flex;
		ShowingSplitUI = true;
		
		Log.Info( $"Showing split UI for slot {slot}, max: {maxAmount}" );
	}
	
	public void HideSplitItemUI()
	{
		if ( splitItemPanel == null ) return;
		
		splitItemPanel.Style.Display = DisplayMode.None;
		ShowingSplitUI = false;
		splitSlot = -1;
		
		Log.Info( "Hidden split item UI" );
	}
	
	private void HandleSplitItemInput()
	{
		var inventory = GetLocalPlayer()?.GameObject?.Components?.Get<PlayerInventory>();
		if ( inventory == null || splitSlot < 0 ) return;
		
		var slot = inventory.Slots[splitSlot];
		int maxAmount = slot.Quantity;
		
		// Scroll wheel to adjust amount
		float scroll = Input.MouseWheel.y;
		if ( scroll != 0 )
		{
			int adjustment = (int)(maxAmount * 0.1f);
			if ( adjustment < 1 ) adjustment = 1;
			
			if ( scroll > 0 )
			{
				splitAmount = Math.Min( splitAmount + adjustment, maxAmount - 1 );
			}
			else
			{
				splitAmount = Math.Max( splitAmount - adjustment, 1 );
			}
			
			splitAmountLabel.Text = splitAmount.ToString();
		}
		
		// Enter/E to confirm
		if ( Input.Pressed( "use" ) || Input.Pressed( "jump" ) )
		{
			inventory.ConfirmSplitItem( splitSlot, splitAmount );
			HideSplitItemUI();
		}
		
		// ESC/G to cancel
		if ( Input.Pressed( "menu" ) || Input.Pressed( "drop" ) )
		{
			HideSplitItemUI();
		}
	}
	
	private void ShowItemName( string itemName, bool isCash )
	{
		if ( itemNameLabel == null ) return;
		
		currentDisplayedItem = itemName;
		timeSinceItemChanged = 0;
		isShowingItemName = true;
		
		itemNameLabel.Text = itemName;
		itemNameLabel.Style.FontColor = isCash ? Color.FromRgba( 0x2ECC71ff ) : Color.White;
	}
	
	private void UpdateItemNameDisplay()
	{
		if ( itemNameLabel == null || !isShowingItemName ) return;
		
		float elapsed = timeSinceItemChanged;
		float opacity = 0f;
		
		if ( elapsed < ItemNameFadeInTime )
		{
			// Fade in
			opacity = elapsed / ItemNameFadeInTime;
		}
		else if ( elapsed < ItemNameFadeInTime + ItemNameDisplayTime )
		{
			// Display (fully visible)
			opacity = 1f;
		}
		else if ( elapsed < ItemNameFadeInTime + ItemNameDisplayTime + ItemNameFadeOutTime )
		{
			// Fade out
			float fadeProgress = (elapsed - ItemNameFadeInTime - ItemNameDisplayTime) / ItemNameFadeOutTime;
			opacity = 1f - fadeProgress;
		}
		else
		{
			// Completely hidden
			opacity = 0f;
			isShowingItemName = false;
		}
		
		itemNameLabel.Style.Opacity = opacity;
	}

	public void SetSlotNumbersVisible( bool visible )
	{
		for ( int i = 0; i < 10; i++ )
		{
			if ( slotKeyLabels[i] != null )
			{
				// Never show the cash slot (slot 9) number
				if ( i == 9 )
				{
					slotKeyLabels[i].Style.Opacity = 0;
				}
				else
				{
					slotKeyLabels[i].Style.Opacity = visible ? 1.0f : 0.0f;
				}
			}
		}
	}

	public void RefreshHUDLayer()
	{
		// Destroy and rebuild centerGroup to force it to render on top
		if ( centerGroup != null )
		{
			centerGroup.Delete();
			centerGroup = null;
		}

		// Rebuild just the centerGroup portion
		var root = Panel;
		
		// Bottom center container
		centerGroup = new Panel();
		centerGroup.Parent = root;
		centerGroup.Style.Position = PositionMode.Absolute;
		centerGroup.Style.Bottom = Length.Pixels( 30 );
		centerGroup.Style.Width = Length.Percent( 100 );
		centerGroup.Style.Display = DisplayMode.Flex;
		centerGroup.Style.FlexDirection = FlexDirection.Row;
		centerGroup.Style.JustifyContent = Justify.Center;
		centerGroup.Style.AlignItems = Align.Center;
		centerGroup.Style.ZIndex = 200; // Above ShelfUI overlay

		// Main HUD row
		hudRow = new Panel();
		hudRow.Parent = centerGroup;
		hudRow.AddClass( "hud-row" );
		hudRow.Style.Display = DisplayMode.Flex;
		hudRow.Style.FlexDirection = FlexDirection.Row;
		hudRow.Style.AlignItems = Align.Center;
		hudRow.Style.BackgroundColor = Color.FromRgba( 0x1E1E1EB3 );
		hudRow.Style.Padding = Length.Pixels( 12 );

		// Rebuild health box
		healthBox = new Panel();
		healthBox.Parent = hudRow;
		healthBox.AddClass( "stat-box" );
		healthBox.Style.Width = Length.Pixels( 64 );
		healthBox.Style.Height = Length.Pixels( 64 );
		healthBox.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		healthBox.Style.BorderWidth = 2;
		healthBox.Style.BorderColor = Color.FromRgba( 0xCC3333ff );
		healthBox.Style.Display = DisplayMode.Flex;
		healthBox.Style.AlignItems = Align.Center;
		healthBox.Style.JustifyContent = Justify.Center;
		healthBox.Style.MarginRight = Length.Pixels( 12 );
	
		healthLabel = new Label();
		healthLabel.Parent = healthBox;
		healthLabel.Style.FontColor = Color.FromRgba( 0xCC3333ff );
		healthLabel.Style.FontSize = Length.Pixels( 18 );
		healthLabel.Style.FontWeight = 700;
		healthLabel.Text = lastHealth >= 0 ? lastHealth.ToString() : "100";

		// Separator
		var sep1 = new Panel();
		sep1.Parent = hudRow;
		sep1.Style.Width = Length.Pixels( 2 );
		sep1.Style.Height = Length.Pixels( 40 );
		sep1.Style.BackgroundColor = Color.FromRgba( 0x666666ff );
		sep1.Style.MarginLeft = Length.Pixels( 12 );
		sep1.Style.MarginRight = Length.Pixels( 12 );

		// Rebuild inventory slots
		for ( int i = 0; i < 10; i++ )
		{
			// Add separator before the cash slot (slot 9)
			if ( i == 9 )
			{
				var sepBeforeCash = new Panel();
				sepBeforeCash.Parent = hudRow;
				sepBeforeCash.Style.Width = Length.Pixels( 2 );
				sepBeforeCash.Style.Height = Length.Pixels( 40 );
				sepBeforeCash.Style.BackgroundColor = Color.FromRgba( 0x666666ff );
				sepBeforeCash.Style.MarginLeft = Length.Pixels( 12 );
				sepBeforeCash.Style.MarginRight = Length.Pixels( 12 );
			}

			int displayNum = (i + 1) % 10;

			var slot = new Panel();
			slot.Parent = hudRow;
			slot.AddClass( "inventory-slot" );
			slot.Style.Width = Length.Pixels( 64 );
			slot.Style.Height = Length.Pixels( 64 );
			slot.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
			slot.Style.BorderWidth = 2;
			slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
			slot.Style.MarginLeft = (i == 0) ? Length.Pixels( 12 ) : Length.Pixels( 6 );
			slot.Style.MarginRight = Length.Pixels( 6 );
			slot.Style.Display = DisplayMode.Flex;
			slot.Style.AlignItems = Align.Center;
			slot.Style.JustifyContent = Justify.Center;
			slot.Style.Position = PositionMode.Relative;
			inventorySlots[i] = slot;

			// Add hover effect
			int slotIndex = i;
			slot.AddEventListener( "onmouseover", ( PanelEvent e ) =>
			{
				slot.Style.BorderColor = Color.FromRgba( 0x3399FFff );
				slot.Style.BorderWidth = 3;
			} );

			slot.AddEventListener( "onmouseout", ( PanelEvent e ) =>
			{
				if ( slotIndex == lastActiveSlot )
				{
					slot.Style.BorderColor = Color.FromRgba( 0xFFFFFFff );
				}
				else
				{
					slot.Style.BorderColor = Color.FromRgba( 0x666666ff );
				}
				slot.Style.BorderWidth = 2;
			} );

			// Drag from HUD
			slot.AddEventListener( "onmousedown", ( PanelEvent e ) =>
			{
				var shelfUI = Scene.GetAllComponents<ShelfUI>().FirstOrDefault();
				if ( shelfUI != null && shelfUI.IsOpen )
				{
					shelfUI.StartDragFromHUD( slotIndex );
				}
			} );

			// Drop to HUD
			slot.AddEventListener( "onmouseup", ( PanelEvent e ) =>
			{
				var shelfUI = Scene.GetAllComponents<ShelfUI>().FirstOrDefault();
				if ( shelfUI != null && shelfUI.IsDragging )
				{
					shelfUI.EndDragToHUD( slotIndex );
				}
			} );

			// Slot number label
			var slotLabel = new Label();
			slotLabel.Parent = slot;
			slotLabel.Style.Position = PositionMode.Absolute;
			slotLabel.Style.Top = Length.Pixels( 2 );
			slotLabel.Style.Left = Length.Pixels( 4 );
			slotLabel.Style.FontColor = Color.FromRgba( 0xAAAAAAff );
			slotLabel.Style.FontSize = Length.Pixels( 12 );
			slotLabel.Style.FontWeight = 700;
			slotLabel.Text = displayNum.ToString();
			slotLabel.Style.PointerEvents = PointerEvents.None;
			slotKeyLabels[i] = slotLabel;

			// Item icon/model panel
			var iconPanel = new Panel();
			iconPanel.Parent = slot;
			iconPanel.Style.Width = Length.Percent( 100 );
			iconPanel.Style.Height = Length.Percent( 100 );
			iconPanel.Style.Display = DisplayMode.Flex;
			iconPanel.Style.AlignItems = Align.Center;
			iconPanel.Style.JustifyContent = Justify.Center;
			iconPanel.Style.PointerEvents = PointerEvents.None;
			slotIconPanels[i] = iconPanel;

			// Item quantity label
			var qtyLabel = new Label();
			qtyLabel.Parent = slot;
			qtyLabel.Style.Position = PositionMode.Absolute;
			qtyLabel.Style.Bottom = Length.Pixels( 2 );
			qtyLabel.Style.Right = Length.Pixels( 4 );
			qtyLabel.Style.FontColor = Color.White;
			qtyLabel.Style.FontSize = Length.Pixels( 14 );
			qtyLabel.Style.FontWeight = 700;
			qtyLabel.Text = "";
			qtyLabel.Style.PointerEvents = PointerEvents.None;
			slotQtyLabels[i] = qtyLabel;

			// Item name label
			var nameLabel = new Label();
			nameLabel.Parent = slot;
			nameLabel.Style.Position = PositionMode.Absolute;
			nameLabel.Style.Bottom = Length.Pixels( -25 );
			nameLabel.Style.Left = Length.Percent( 50 );
			nameLabel.Style.MarginLeft = Length.Pixels( -100 );
			nameLabel.Style.Width = Length.Pixels( 200 );
			nameLabel.Style.FontColor = Color.White;
			nameLabel.Style.FontSize = Length.Pixels( 12 );
			nameLabel.Style.FontWeight = 600;
			nameLabel.Style.TextAlign = TextAlign.Center;
			nameLabel.Text = "";
			nameLabel.Style.PointerEvents = PointerEvents.None;
			slotNameLabels[i] = nameLabel;
		}

		// Rebuild money display
		var sep2 = new Panel();
		sep2.Parent = hudRow;
		sep2.Style.Width = Length.Pixels( 2 );
		sep2.Style.Height = Length.Pixels( 40 );
		sep2.Style.BackgroundColor = Color.FromRgba( 0x666666ff );
		sep2.Style.MarginLeft = Length.Pixels( 12 );
		sep2.Style.MarginRight = Length.Pixels( 12 );

		moneyBox = new Panel();
		moneyBox.Parent = hudRow;
		moneyBox.AddClass( "money-box" );
		moneyBox.Style.Display = DisplayMode.Flex;
		moneyBox.Style.FlexDirection = FlexDirection.Column;
		moneyBox.Style.Width = Length.Pixels( 200 );
		moneyBox.Style.BackgroundColor = Color.FromRgba( 0x0A0A0AB3 );
		moneyBox.Style.Padding = Length.Pixels( 8 );
		moneyBox.Style.MarginLeft = Length.Pixels( 12 );

		var cashRow = new Panel();
		cashRow.Parent = moneyBox;
		cashRow.Style.Display = DisplayMode.Flex;
		cashRow.Style.FlexDirection = FlexDirection.Row;
		cashRow.Style.JustifyContent = Justify.SpaceBetween;
		cashRow.Style.AlignItems = Align.Center;
		cashRow.Style.MarginBottom = Length.Pixels( 4 );

		cashTitleLabel = new Label();
		cashTitleLabel.Parent = cashRow;
		cashTitleLabel.Style.FontColor = Color.FromRgba( 0x2ECC71ff );
		cashTitleLabel.Style.FontSize = Length.Pixels( 14 );
		cashTitleLabel.Style.FontWeight = 700;
		cashTitleLabel.Text = "CASH:";

		cashAmountLabel = new Label();
		cashAmountLabel.Parent = cashRow;
		cashAmountLabel.Style.FontColor = Color.FromRgba( 0x2ECC71ff );
		cashAmountLabel.Style.FontSize = Length.Pixels( 16 );
		cashAmountLabel.Style.FontWeight = 700;
		cashAmountLabel.Text = lastCash >= 0 ? $"${lastCash:N0}" : "$0";

		var bankRow = new Panel();
		bankRow.Parent = moneyBox;
		bankRow.Style.Display = DisplayMode.Flex;
		bankRow.Style.FlexDirection = FlexDirection.Row;
		bankRow.Style.JustifyContent = Justify.SpaceBetween;
		bankRow.Style.AlignItems = Align.Center;

		var bankTitle = new Label();
		bankTitle.Parent = bankRow;
		bankTitle.Style.FontColor = Color.FromRgba( 0x3498DBff );
		bankTitle.Style.FontSize = Length.Pixels( 14 );
		bankTitle.Style.FontWeight = 700;
		bankTitle.Text = "BANK:";

		bankLabel = new Label();
		bankLabel.Parent = bankRow;
		bankLabel.Style.FontColor = Color.FromRgba( 0x3498DBff );
		bankLabel.Style.FontSize = Length.Pixels( 16 );
		bankLabel.Style.FontWeight = 700;
		bankLabel.Text = lastBank >= 0 ? $"${lastBank:N0}" : "$0";

		// Force update to show current state
		lastHealth = -1;
		lastCash = -1;
		lastBank = -1;
		lastActiveSlot = -1;
	}
}
