using Sandbox;
using System.Collections.Generic;

public class InventorySlot
{
    public string ItemName { get; set; } = "";
    public int Quantity { get; set; } = 0;
    public GameObject ItemObject { get; set; } // Reference to the actual GameObject
    public InteractableEntity ItemEntity { get; set; } // Reference to the InteractableEntity component
    public bool IsEmpty => string.IsNullOrEmpty( ItemName ) || Quantity <= 0;
}

public class PlayerInventory : Component
{
    public const int MaxSlots = 10;
    
    [Sync, Property]
    public int ActiveSlot { get; set; } = 0;
    
    public InventorySlot[] Slots { get; private set; } = new InventorySlot[MaxSlots];
    
    // Hands interaction state - includes wallet slot with $0 cash
    public bool IsUsingHands 
    { 
        get 
        {
            if ( Slots == null || ActiveSlot < 0 || ActiveSlot >= MaxSlots || Slots[ActiveSlot] == null )
                return false;
            
            // Wallet slot (9) with $0 acts as hands
            if ( ActiveSlot == 9 )
            {
                var wallet = GameObject?.Components?.Get<Wallet>();
                return wallet != null && wallet.Money == 0;
            }
            
            // Other slots act as hands when empty
            return Slots[ActiveSlot].IsEmpty;
        }
    }
    public GameObject HeldObject { get; set; } // For physics grab
    public GameObject EquippedObject { get; set; } // For equipped items (weapons, tools)
    
    // Grab system properties
    private Rigidbody heldBody;
    private float savedLinDamp;
    private float savedAngDamp;
    private const float HoldDistance = 80f;
    private const float HoldLerpSpeed = 12f;

    // Drop system
    private TimeSince timeSinceDropPressed;
    private bool isHoldingDrop = false;
    private const float HoldDropThreshold = 0.3f; // Hold for 0.3 seconds to show drop UI

    protected override void OnStart()
    {
        base.OnStart();
        
        // Initialize slots
        for ( int i = 0; i < MaxSlots; i++ )
        {
            Slots[i] = new InventorySlot();
        }
        
        Log.Info( $"PlayerInventory started on {GameObject.Name}" );
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        
        // Handle number key input (1-0 keys)
        if ( Input.Pressed( "slot1" ) ) SetActiveSlot( 0 );
        if ( Input.Pressed( "slot2" ) ) SetActiveSlot( 1 );
        if ( Input.Pressed( "slot3" ) ) SetActiveSlot( 2 );
        if ( Input.Pressed( "slot4" ) ) SetActiveSlot( 3 );
        if ( Input.Pressed( "slot5" ) ) SetActiveSlot( 4 );
        if ( Input.Pressed( "slot6" ) ) SetActiveSlot( 5 );
        if ( Input.Pressed( "slot7" ) ) SetActiveSlot( 6 );
        if ( Input.Pressed( "slot8" ) ) SetActiveSlot( 7 );
        if ( Input.Pressed( "slot9" ) ) SetActiveSlot( 8 );
        if ( Input.Pressed( "slot0" ) ) SetActiveSlot( 9 );
        
        // Handle mouse wheel scrolling
        float scroll = Input.MouseWheel.y;
        if ( scroll != 0 )
        {
            int newSlot = ActiveSlot + (scroll > 0 ? -1 : 1);
            if ( newSlot < 0 ) newSlot = MaxSlots - 1;
            if ( newSlot >= MaxSlots ) newSlot = 0;
            SetActiveSlot( newSlot );
        }
        
        // Debug: Check E key every frame
        if ( Input.Pressed( "use" ) )
        {
            Log.Info( $"E pressed! IsUsingHands: {IsUsingHands}, ActiveSlot: {ActiveSlot}, Slot Empty: {Slots[ActiveSlot].IsEmpty}" );
            
            // First check for interactable entities (shelves, etc) - this works regardless of what's in hands
            if ( CheckForInteractables() )
            {
                return; // Interaction handled, don't continue to hands/item logic
            }
        }
        
        // Hands mode interactions (only when active slot is empty)
        if ( IsUsingHands )
        {
            HandleHandsInteraction();
        }
        else
        {
            // Active slot has an item - handle item-specific interactions
            HandleItemInteraction();
        }
    }

    public void SetActiveSlot( int slot )
    {
        if ( slot >= 0 && slot < MaxSlots )
        {
            // Unequip current slot item
            if ( ActiveSlot >= 0 && ActiveSlot < MaxSlots )
            {
                var currentSlot = Slots[ActiveSlot];
                if ( !currentSlot.IsEmpty && currentSlot.ItemEntity != null )
                {
                    currentSlot.ItemEntity.OnUnequip( this );
                }
            }

            ActiveSlot = slot;

            // Equip new slot item
            var newSlot = Slots[ActiveSlot];
            if ( !newSlot.IsEmpty && newSlot.ItemEntity != null )
            {
                newSlot.ItemEntity.OnEquip( this );
            }
        }
    }

    public bool AddItem( string itemName, int quantity = 1 )
    {
        // Try to stack with existing item
        for ( int i = 0; i < MaxSlots; i++ )
        {
            if ( Slots[i].ItemName == itemName )
            {
                Slots[i].Quantity += quantity;
                return true;
            }
        }
        
        // Find empty slot
        for ( int i = 0; i < MaxSlots; i++ )
        {
            if ( Slots[i].IsEmpty )
            {
                Slots[i].ItemName = itemName;
                Slots[i].Quantity = quantity;
                return true;
            }
        }
        
        return false; // Inventory full
    }

    /// <summary>
    /// Add an InteractableEntity to the inventory
    /// </summary>
    public bool AddItemObject( InteractableEntity entity )
    {
        if ( entity == null ) return false;

        // Try to stack with existing item if it can stack
        if ( entity.MaxStackSize > 1 )
        {
            for ( int i = 0; i < MaxSlots; i++ )
            {
                if ( Slots[i].ItemName == entity.DisplayName && 
                     Slots[i].Quantity < entity.MaxStackSize )
                {
                    Slots[i].Quantity++;
                    return true;
                }
            }
        }
        
        // Try to add to active slot first (skip wallet slot 9)
        if ( ActiveSlot != 9 && Slots[ActiveSlot].IsEmpty )
        {
            Slots[ActiveSlot].ItemName = entity.DisplayName;
            Slots[ActiveSlot].Quantity = 1;
            Slots[ActiveSlot].ItemObject = entity.GameObject;
            Slots[ActiveSlot].ItemEntity = entity;
            
            Log.Info( $"Added {entity.DisplayName} to active slot {ActiveSlot}" );
            
            // Auto-equip the item
            entity.OnEquip( this );
            
            return true;
        }
        
        // Find next empty slot after active slot (skip wallet slot 9)
        for ( int i = 0; i < MaxSlots; i++ )
        {
            int slotIndex = (ActiveSlot + i + 1) % MaxSlots;
            if ( slotIndex == 9 ) continue; // Skip wallet slot
            if ( Slots[slotIndex].IsEmpty )
            {
                Slots[slotIndex].ItemName = entity.DisplayName;
                Slots[slotIndex].Quantity = 1;
                Slots[slotIndex].ItemObject = entity.GameObject;
                Slots[slotIndex].ItemEntity = entity;
                
                Log.Info( $"Added {entity.DisplayName} to slot {slotIndex}" );
                return true;
            }
        }
        
        return false; // Inventory full
    }

    public bool RemoveItem( int slot, int quantity = 1 )
    {
        if ( slot >= 0 && slot < MaxSlots && !Slots[slot].IsEmpty )
        {
            Slots[slot].Quantity -= quantity;
            if ( Slots[slot].Quantity <= 0 )
            {
                Slots[slot].ItemName = "";
                Slots[slot].Quantity = 0;
            }
            return true;
        }
        return false;
    }

    private void HandleHandsInteraction()
    {
        // E - Check for interactable entities first
        if ( Input.Pressed( "use" ) )
        {
            Log.Info( "E pressed in HandleHandsInteraction" );
            
            // Raycast to find interactable objects
            var camera = Scene.Camera;
            if ( camera != null )
            {
                var ray = camera.ScreenPixelToRay( Screen.Size / 2 );
                var trace = Scene.Trace.Ray( ray, 150f )
                    .IgnoreGameObject( GameObject )
                    .WithoutTags( "trigger" )
                    .Run();

                if ( trace.Hit && trace.GameObject != null )
                {
                    Log.Info( $"Raycast hit: {trace.GameObject.Name}" );
                    
                    // Check if it has InteractableEntity component
                    var interactable = trace.GameObject.Components.Get<InteractableEntity>();
                    if ( interactable != null )
                    {
                        Log.Info( $"Found InteractableEntity on {trace.GameObject.Name}, CanPickup: {interactable.CanPickup}" );
                        // Always call OnInteract - it handles the logic internally
                        interactable.OnInteract( this );
                        return; // Don't do normal grab pickup
                    }
                    else
                    {
                        Log.Info( $"No InteractableEntity on {trace.GameObject.Name}" );
                    }

                    // Legacy support: Check if it's a MoneyStack without InteractableEntity
                    var moneyStack = trace.GameObject.Components.Get<MoneyStack>();
                    if ( moneyStack != null )
                    {
                        Log.Info( "Found MoneyStack (legacy path)" );
                        var player = GameObject.Components.Get<Player>();
                        if ( player != null )
                        {
                            moneyStack.Pickup( player );
                            return; // Don't do normal pickup
                        }
                    }
                }
                else
                {
                    Log.Info( "Raycast didn't hit anything" );
                }
            }

            // Normal physics grab pickup/drop if no interactable object found
            if ( HeldObject != null )
            {
                Log.Info( "Dropping object" );
                DropObject();
            }
            else
            {
                Log.Info( "Trying to pick up object with hands" );
                TryPickupObject();
            }
        }
        
        // Left click - Throw object
        if ( Input.Pressed( "attack1" ) && HeldObject != null )
        {
            ThrowObject();
        }
    }

    private void TryPickupObject()
    {
        // Raycast from camera
        var camera = Scene.Camera;
        if ( camera == null )
        {
            Log.Warning( "TryPickupObject: Camera is null!" );
            return;
        }

        Log.Info( $"Camera found: {camera}" );
        var ray = camera.ScreenPixelToRay( Screen.Size / 2 );
        Log.Info( $"Raycasting from {ray.Position} in direction {ray.Forward}" );
        
        var trace = Scene.Trace.Ray( ray, 150f )
            .IgnoreGameObject( GameObject )
            .WithoutTags( "player", "trigger" )
            .Run();

        Log.Info( $"Trace Hit: {trace.Hit}, Distance: {trace.Distance}" );

        if ( trace.Hit && trace.GameObject != null )
        {
            var hitObject = trace.GameObject;
            Log.Info( $"Hit object: {hitObject.Name}" );
            
            // Don't pick up players
            if ( hitObject == GameObject || hitObject.Components.Get<Player>() != null )
            {
                Log.Info( "Object is a player, skipping" );
                return;
            }

            // Check if it has InteractableEntity and if it allows hand grabbing
            var interactable = hitObject.Components.Get<InteractableEntity>();
            if ( interactable != null && !interactable.CanGrabWithHands )
            {
                Log.Info( $"Object {hitObject.Name} cannot be grabbed with hands" );
                return;
            }
            
            // Don't pick up objects without Rigidbody (static props)
            var rb = hitObject.Components.Get<Rigidbody>();
            if ( rb == null )
            {
                Log.Info( $"Object {hitObject.Name} has no Rigidbody" );
                return;
            }
            
            // Don't pick up very large/heavy objects (optional mass check)
            if ( rb.PhysicsBody != null && rb.PhysicsBody.Mass > 500f )
            {
                Log.Info( $"Object too heavy: {rb.PhysicsBody.Mass}kg" );
                return;
            }

            HeldObject = hitObject;
            heldBody = rb;
            
            // Save original physics state
            savedLinDamp = heldBody.LinearDamping;
            savedAngDamp = heldBody.AngularDamping;
            
            // Modify physics for grabbing
            heldBody.Gravity = false;
            heldBody.LinearDamping = 8f;
            heldBody.AngularDamping = 8f;
            heldBody.Velocity = Vector3.Zero;
            heldBody.AngularVelocity = Vector3.Zero;
            
            Log.Info( $"Successfully picked up: {hitObject.Name}" );
        }
        else
        {
            Log.Info( "Raycast didn't hit anything" );
        }
    }

    private void DropObject()
    {
        if ( HeldObject == null ) return;
        
        if ( heldBody != null && heldBody.IsValid )
        {
            heldBody.Gravity = true;
            heldBody.LinearDamping = savedLinDamp;
            heldBody.AngularDamping = savedAngDamp;
            heldBody.Velocity *= 0.6f;
            heldBody.AngularVelocity *= 0.8f;
        }
        
        HeldObject = null;
        heldBody = null;
    }

    private void ThrowObject()
    {
        if ( HeldObject == null ) return;

        if ( heldBody != null && heldBody.IsValid )
        {
            heldBody.Gravity = true;
            heldBody.LinearDamping = savedLinDamp;
            heldBody.AngularDamping = savedAngDamp;
            
            var camera = Scene.Camera;
            if ( camera != null )
            {
#pragma warning disable CS0618
                float throwForce = 550f;
                heldBody.Velocity = camera.Transform.Rotation.Forward * (throwForce * 0.5f) + heldBody.Velocity * 0.3f;
#pragma warning restore CS0618
            }
            
            heldBody.AngularVelocity *= 0.7f;
        }
        
        HeldObject = null;
        heldBody = null;
    }

    protected override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        // Keep held object in front of camera using velocity
        if ( HeldObject != null && heldBody != null && heldBody.IsValid )
        {
            var camera = Scene.Camera;
            if ( camera != null )
            {
#pragma warning disable CS0618
                var target = camera.WorldPosition + camera.WorldRotation.Forward * HoldDistance;
                var toTarget = target - heldBody.Transform.Position;
                var desiredVelocity = toTarget * HoldLerpSpeed;
                
                heldBody.Velocity = desiredVelocity;
                heldBody.AngularVelocity = Vector3.Zero;
#pragma warning restore CS0618
            }
        }
    }

    private bool CheckForInteractables()
    {
        var camera = Scene.Camera;
        if ( camera == null ) return false;

        var ray = camera.ScreenPixelToRay( Screen.Size / 2 );
        var trace = Scene.Trace.Ray( ray, 150f )
            .IgnoreGameObject( GameObject )
            .WithoutTags( "trigger" )
            .Run();

        if ( trace.Hit && trace.GameObject != null )
        {
            Log.Info( $"CheckForInteractables: Raycast hit {trace.GameObject.Name}" );
            
            // Check if it has InteractableEntity component
            var interactable = trace.GameObject.Components.Get<InteractableEntity>();
            if ( interactable != null )
            {
                Log.Info( $"Found InteractableEntity on {trace.GameObject.Name}, calling OnInteract" );
                interactable.OnInteract( this );
                return true; // Interaction handled
            }
        }

        return false; // No interactable found
    }

    /// <summary>
    /// Handle interactions when player has an item equipped in the active slot
    /// </summary>
    private void HandleItemInteraction()
    {
        var slot = Slots[ActiveSlot];
        if ( slot.IsEmpty || slot.ItemEntity == null ) return;

        // Handle item-specific inputs here
        // You can add custom item interaction logic here based on tags

        // G key - drop item (hold for multiple, tap for single)
        if ( Input.Down( "drop" ) )
        {
            if ( !isHoldingDrop )
            {
                timeSinceDropPressed = 0;
                isHoldingDrop = true;
            }
            
            // If held long enough, show drop UI for quantity selection
            if ( timeSinceDropPressed >= HoldDropThreshold && slot.Quantity > 1 )
            {
                ShowDropUI( ActiveSlot );
                isHoldingDrop = false; // Reset so we don't keep showing it
            }
        }
        else if ( Input.Released( "drop" ) && isHoldingDrop )
        {
            // Quick press - just drop 1 item or entire slot
            bool wasLongHold = timeSinceDropPressed >= HoldDropThreshold;
            isHoldingDrop = false;
            
            // Slot 9 ("0" key) is the dedicated wallet slot - handle cash
            if ( ActiveSlot == 9 )
            {
                // For cash, always show UI if we have any amount
                var wallet = GameObject.Components.Get<Wallet>();
                if ( wallet != null && wallet.Money > 0 )
                {
                    DropCash();
                }
            }
            else
            {
                // Don't process quick press if we already showed the UI from hold
                if ( !wasLongHold )
                {
                    // If only 1 item, drop it directly
                    if ( slot.Quantity == 1 )
                    {
                        DropItem( ActiveSlot, 1 );
                    }
                    else
                    {
                        // Multiple items - show drop UI
                        ShowDropUI( ActiveSlot );
                    }
                }
            }
        }
    }
    
    private void ShowDropUI( int slot )
    {
        var hud = Scene.GetAllComponents<PlayerHUD>().FirstOrDefault( h => h.Panel != null );
        if ( hud != null )
        {
            hud.ShowSplitItemUI( slot, Slots[slot].Quantity );
        }
    }

    /// <summary>
    /// Drop an item from inventory slot
    /// </summary>
    public void DropItem( int slot, int quantity = -1 )
    {
        if ( slot < 0 || slot >= MaxSlots || Slots[slot].IsEmpty ) return;

        var itemSlot = Slots[slot];
        
        // Default to dropping all if quantity not specified
        if ( quantity < 0 ) quantity = itemSlot.Quantity;
        quantity = System.Math.Min( quantity, itemSlot.Quantity );
        
        if ( itemSlot.ItemEntity != null )
        {
            // Unequip if it was equipped
            if ( slot == ActiveSlot )
            {
                itemSlot.ItemEntity.OnUnequip( this );
            }

            // Re-enable the GameObject in the world
            var itemObj = itemSlot.ItemObject;
            if ( itemObj != null && itemObj.IsValid )
            {
                itemObj.Enabled = true;
                itemObj.SetParent( null );

                // Position in front of player
                var camera = Scene.Camera;
                if ( camera != null )
                {
#pragma warning disable CS0618
                    itemObj.WorldPosition = camera.WorldPosition + camera.WorldRotation.Forward * 80f;
                    itemObj.WorldRotation = camera.WorldRotation;
#pragma warning restore CS0618
                }

                // Re-enable physics and wake it up
                var rb = itemObj.Components.Get<Rigidbody>();
                if ( rb != null )
                {
                    rb.Enabled = true;
                    rb.Gravity = true;
                    rb.Velocity = Vector3.Zero;
                    rb.AngularVelocity = Vector3.Zero;
                    
                    // Wake up the physics body
                    if ( rb.PhysicsBody != null )
                    {
                        rb.PhysicsBody.Enabled = true;
                        rb.PhysicsBody.Sleeping = false; // Wake it up!
                    }
                }

                // Re-enable colliders
                var colliders = itemObj.Components.GetAll<Collider>();
                foreach ( var col in colliders )
                {
                    col.Enabled = true;
                }

                Log.Info( $"Dropped {quantity}x {itemSlot.ItemName} from slot {slot}" );
            }
        }

        // Reduce quantity or clear the slot
        itemSlot.Quantity -= quantity;
        if ( itemSlot.Quantity <= 0 )
        {
            Slots[slot].ItemName = "";
            Slots[slot].Quantity = 0;
            Slots[slot].ItemObject = null;
            Slots[slot].ItemEntity = null;
        }
    }
    
    /// <summary>
    /// Confirm split item operation from UI
    /// </summary>
    public void ConfirmSplitItem( int slot, int amount )
    {
        if ( slot < 0 || slot >= MaxSlots || Slots[slot].IsEmpty ) return;
        
        var itemSlot = Slots[slot];
        if ( amount >= itemSlot.Quantity )
        {
            // Dropping entire stack
            DropItem( slot );
        }
        else
        {
            // Split the stack - drop specified amount
            DropItem( slot, amount );
        }
        
        Log.Info( $"Split confirmed: {amount} from slot {slot}" );
    }

    /// <summary>
    /// Unequip the currently equipped object
    /// </summary>
    public void UnequipObject()
    {
        if ( EquippedObject != null && EquippedObject.IsValid )
        {
            // Hide it but keep in inventory
            EquippedObject.Enabled = false;
            EquippedObject.SetParent( null );

            // Re-enable physics components (but object is still disabled)
            var rb = EquippedObject.Components.Get<Rigidbody>();
            if ( rb != null )
            {
                rb.Enabled = true;
                if ( rb.PhysicsBody != null )
                {
                    rb.PhysicsBody.Enabled = true;
                }
            }

            // Re-enable colliders
            var colliders = EquippedObject.Components.GetAll<Collider>();
            foreach ( var col in colliders )
            {
                col.Enabled = true;
            }
        }

        EquippedObject = null;
    }

    /// <summary>
    /// Drop cash from the wallet slot. Shows UI to select amount.
    /// </summary>
    private void DropCash()
    {
        var player = GameObject.Components.Get<Player>();
        if ( player == null ) return;

        var wallet = GameObject.Components.Get<Wallet>();
        if ( wallet == null || wallet.Money <= 0 ) return;

        // Show UI to select amount
        var hud = Scene.GetAllComponents<PlayerHUD>().FirstOrDefault();
        if ( hud != null )
        {
            hud.ShowDropCashUI( wallet.Money );
        }
    }
    
    /// <summary>
    /// Called by HUD when user confirms drop amount
    /// </summary>
    public void ConfirmDropCash( int amount )
    {
        var player = GameObject.Components.Get<Player>();
        if ( player == null ) return;

        var wallet = GameObject.Components.Get<Wallet>();
        if ( wallet == null || wallet.Money < amount || amount <= 0 ) return;

        Log.Info( $"Dropping ${amount} cash" );

        // Spawn cash prefab
        var cashPrefab = ResourceLibrary.Get<PrefabFile>( "prefabs/entities/cash.prefab" );
        if ( cashPrefab == null )
        {
            Log.Warning( "DropCash: Could not find cash.prefab" );
            return;
        }

        var prefabScene = SceneUtility.GetPrefabScene( cashPrefab );
        var cashObj = prefabScene.Clone();
        if ( cashObj == null )
        {
            Log.Warning( "DropCash: Failed to instantiate cash prefab" );
            return;
        }
        
        cashObj.SetParent( Scene );
        // Position in front of player
        var camera = Scene.Camera;
        if ( camera != null )
        {
#pragma warning disable CS0618
            cashObj.WorldPosition = camera.WorldPosition + camera.WorldRotation.Forward * 80f;
            cashObj.WorldRotation = camera.WorldRotation;
#pragma warning restore CS0618
        }

        // Set the value on the MoneyStack component
        var moneyStack = cashObj.Components.Get<MoneyStack>();
        if ( moneyStack != null )
        {
            moneyStack.Value = amount;
        }

        // Remove money from wallet
        wallet.RemoveMoney( amount );

        Log.Info( $"Dropped cash stack worth ${amount}" );
    }
}