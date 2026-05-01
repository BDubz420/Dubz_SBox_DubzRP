using Sandbox;
using System;
using System.Collections.Generic;

namespace NewRP.Modules.Inventory;

public sealed class WeaponInventoryComponent : Component
{
    public List<WeaponSlot> Slots { get; private set; } = new();

    public int ActiveIndex { get; private set; } = -1;

    public event Action<int> OnWeaponChanged;

    protected override void OnStart()
    {
        if ( IsProxy )
            return;

        Slots = new List<WeaponSlot>
        {
            new WeaponSlot( "Hands", "Melee / Hands" ),
            new WeaponSlot( "Physgun", "Physics Gun" ),
            new WeaponSlot( "Toolgun", "Tool Gun" ),
            new WeaponSlot( "Pistol", "Sidearm" ),
            new WeaponSlot( "SMG", "SMG" ),
            new WeaponSlot( "Shotgun", "Shotgun" ),
            new WeaponSlot( "Rifle", "Rifle" ),
            new WeaponSlot( "Sniper", "Sniper" ),
        };

        AddWeapon( 0, "Hands" );
        AddWeapon( 1, "Physics Gun" );
        AddWeapon( 2, "Tool Gun" );

        ActiveIndex = 0;
        OnWeaponChanged?.Invoke( ActiveIndex );
    }

    public void AddWeapon( int slotIndex, string weaponName )
    {
        if ( slotIndex < 0 || slotIndex >= Slots.Count )
            return;

        Slots[slotIndex].Weapon = weaponName;
    }

    public void RemoveWeapon( int slotIndex )
    {
        if ( slotIndex < 0 || slotIndex >= Slots.Count )
            return;

        Slots[slotIndex].Weapon = null;
    }

    public void SetActive( int index )
    {
        if ( index < 0 || index >= Slots.Count )
            return;

        if ( !Slots[index].HasWeapon )
            return;

        if ( ActiveIndex == index )
            return;

        ActiveIndex = index;
        OnWeaponChanged?.Invoke( ActiveIndex );
    }

    public void Next()
    {
        if ( Slots.Count == 0 ) return;

        for ( int i = 0; i < Slots.Count; i++ )
        {
            ActiveIndex++;
            if ( ActiveIndex >= Slots.Count )
                ActiveIndex = 0;

            if ( Slots[ActiveIndex].HasWeapon )
            {
                OnWeaponChanged?.Invoke( ActiveIndex );
                return;
            }
        }
    }

    public void Previous()
    {
        if ( Slots.Count == 0 ) return;

        for ( int i = 0; i < Slots.Count; i++ )
        {
            ActiveIndex--;
            if ( ActiveIndex < 0 )
                ActiveIndex = Slots.Count - 1;

            if ( Slots[ActiveIndex].HasWeapon )
            {
                OnWeaponChanged?.Invoke( ActiveIndex );
                return;
            }
        }
    }
}
