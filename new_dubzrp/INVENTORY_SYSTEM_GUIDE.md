# Inventory & Interaction System - Tag-Based Guide

## Overview
The new tag-based inventory and interaction system allows you to easily add tags to any entity in your game world. The system automatically knows how to handle each entity based on its tags, making it extremely easy to add new items, weapons, and interactables.

## Core Components

### 1. InteractableEntity Component
The main component that defines how entities behave. Add this to any GameObject you want players to interact with.

**Key Properties:**
- **EntityTags**: List of tags that define behavior (e.g., "weapon", "consumable", "money")
- **DisplayName**: Name shown in inventory and UI
- **Description**: Item description
- **CanPickup**: Whether the item can be picked up into inventory
- **CanGrabWithHands**: Whether the item can be grabbed with physics hands
- **MaxStackSize**: How many can stack in one inventory slot (1 = no stacking)
- **Weight**: Item weight (affects pickup restrictions)
- **PrefabPath**: Path to prefab for spawning
- **IconPath**: Path to icon texture for UI

### 2. Weapon Component
Add this alongside InteractableEntity for shootable weapons.

**Key Properties:**
- **MaxAmmo**: Magazine size
- **CurrentAmmo**: Current ammo in magazine
- **ReserveAmmo**: Reserve ammunition
- **FireRate**: Time between shots (seconds)
- **Damage**: Damage per shot
- **Range**: Maximum shooting range
- **ReloadTime**: Time to reload
- **IsAutomatic**: Full-auto vs semi-auto

### 3. PlayerInventory (Updated)
Now fully supports the tag-based system with automatic equipping/unequipping.

**Key Features:**
- Automatic item equipping when switching slots
- Tag-based interaction detection
- Weapon firing integration
- Physics grab for props
- Drop/throw mechanics

## Supported Tags

### Common Tags:
- **"weapon"**: Shootable weapons (pistols, rifles, etc.)
- **"money"** / **"cash"**: Currency items
- **"consumable"**: Items that can be consumed
- **"food"**: Edible items
- **"drink"**: Drinkable items  
- **"useable"**: Items with special use actions
- **"prop"**: Physics props that can be grabbed

### Custom Tags:
You can add any custom tags and extend the `InteractableEntity.OnInteract()` method to handle them!

## How to Add a Weapon

### Step 1: Create Weapon Prefab in Editor
1. Create a new GameObject in your scene
2. Add a Model component with your weapon model
3. Add a Rigidbody component (if you want it to be physics-based)
4. Add the **InteractableEntity** component
5. Add the **Weapon** component

### Step 2: Configure InteractableEntity
```
EntityTags: ["weapon"]
DisplayName: "Pistol"
Description: "A standard 9mm pistol"
CanPickup: true
CanGrabWithHands: true
MaxStackSize: 1
Weight: 2.0
```

### Step 3: Configure Weapon
```
WeaponName: "Pistol"
MaxAmmo: 15
CurrentAmmo: 15
ReserveAmmo: 45
FireRate: 0.15 (seconds between shots)
Damage: 20
Range: 5000
ReloadTime: 2.0
IsAutomatic: false (true for full-auto)
```

### Step 4: Save as Prefab
Save your configured GameObject as a prefab in your Assets folder.

### Step 5: Place in World or Spawn
Drop the prefab into your scene or spawn it at runtime!

## How to Add Other Item Types

### Money Stack:
Already supported! Just use the MoneyStack component (automatically gets InteractableEntity).

### Consumable Food Item:
```csharp
// In editor or code:
var food = GameObject.Components.Create<InteractableEntity>();
food.EntityTags = new List<string> { "food", "consumable" };
food.DisplayName = "Apple";
food.CanPickup = true;
food.MaxStackSize = 10; // Can stack 10 apples
```

### Custom Useable Item:
Create a custom class that inherits from InteractableEntity:
```csharp
public class Medkit : InteractableEntity
{
    [Property] public int HealAmount { get; set; } = 50;
    
    protected override void OnStart()
    {
        base.OnStart();
        EntityTags = new List<string> { "useable", "medical" };
        DisplayName = "Medkit";
        CanPickup = true;
    }
    
    public override void OnInteract( PlayerInventory inventory )
    {
        var player = inventory.GameObject.Components.Get<Player>();
        if ( player != null )
        {
            player.Heal( HealAmount );
            Log.Info( $"Used medkit, healed {HealAmount} HP" );
            GameObject.Destroy(); // Remove after use
        }
    }
}
```

## Player Controls

### When Hands Are Empty (Active Slot Empty):
- **E**: Pick up interactable items OR grab props with physics
- **E** (while holding): Drop grabbed prop
- **Left Click** (while holding): Throw grabbed prop
- **Right Click** (while holding): Rotate grabbed prop with mouse

### When Holding a Weapon:
- **Left Click**: Fire weapon (hold for automatic weapons)
- **Right Click**: Aim/Alt fire (ready for implementation)
- **R**: Reload weapon
- **G**: Drop weapon from inventory
- **1-0 Keys**: Switch inventory slots
- **Mouse Wheel**: Scroll through inventory slots

## Extending the System

### Add New Tag Behavior:
Edit `InteractableEntity.OnInteract()` to add new tag handlers:

```csharp
public override void OnInteract( PlayerInventory playerInventory )
{
    if ( HasTag( "yournewtag" ) )
    {
        HandleYourNewTag( playerInventory );
        return;
    }
    
    // Call base for default behavior
    base.OnInteract( playerInventory );
}
```

### Create Specialized Components:
Like `Weapon`, you can create specialized components for other item types:
- Throwables (grenades, flashbangs)
- Tools (lockpicks, crowbars)
- Buildables (construction items)
- Vehicles (car keys with tags)

## Best Practices

1. **Always add InteractableEntity first**, then add specialized components (like Weapon)
2. **Use descriptive tags** that clearly indicate item type and behavior
3. **Set appropriate CanPickup and CanGrabWithHands flags** to control interaction modes
4. **Use MaxStackSize wisely** - stackable items (food, ammo) should be > 1
5. **Test weight restrictions** to prevent picking up massive objects
6. **Create prefabs** for reusable item types
7. **Add custom OnInteract handlers** for unique item behaviors

## Example: Complete Weapon Setup

```csharp
// This would be done in the editor or via code:

// Create GameObject
var weaponObj = Scene.CreateObject();
weaponObj.Name = "AK47";

// Add model
var model = weaponObj.Components.Create<ModelRenderer>();
model.Model = Model.Load( "weapons/ak47.vmdl" );

// Add physics
var rb = weaponObj.Components.Create<Rigidbody>();
rb.PhysicsBody.Mass = 3.5f;

// Add interaction
var interactable = weaponObj.Components.Create<InteractableEntity>();
interactable.EntityTags = new List<string> { "weapon", "rifle" };
interactable.DisplayName = "AK-47";
interactable.Description = "Reliable automatic rifle";
interactable.CanPickup = true;
interactable.CanGrabWithHands = true;
interactable.MaxStackSize = 1;
interactable.Weight = 3.5f;

// Add weapon behavior
var weapon = weaponObj.Components.Create<Weapon>();
weapon.WeaponName = "AK-47";
weapon.MaxAmmo = 30;
weapon.CurrentAmmo = 30;
weapon.ReserveAmmo = 90;
weapon.FireRate = 0.1f;
weapon.Damage = 30f;
weapon.Range = 5000f;
weapon.ReloadTime = 2.5f;
weapon.IsAutomatic = true;
```

## Troubleshooting

**Item won't pick up:**
- Check that `CanPickup = true` in InteractableEntity
- Verify InteractableEntity component is attached
- Check inventory isn't full (10 slots max)

**Weapon won't fire:**
- Ensure Weapon component is attached
- Check that ammo > 0
- Verify weapon is equipped in active inventory slot
- Make sure "weapon" tag is in EntityTags list

**Physics grab not working:**
- Verify `CanGrabWithHands = true`
- Check that active inventory slot is empty
- Ensure object has Rigidbody component
- Check weight isn't > 500kg

**Item falls through world when dropped:**
- Make sure Rigidbody is properly configured
- Check collision meshes exist on the model

## Future Enhancements

Ideas for extending the system:
- Attachment system (weapon scopes, grips)
- Durability/condition system
- Rarity/quality tiers
- Crafting/combining items
- Item modifiers/enchantments
- Trading/dropping to other players
- Persistent inventory saving
