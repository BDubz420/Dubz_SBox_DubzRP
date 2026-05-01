using Sandbox;
using Sandbox.UI;
using NewRP.Modules.Inventory;

namespace NewRP.UI;

public sealed class WeaponSelectorPanel : Panel
{
    private WeaponInventoryComponent _inventory;
    private float _lastInputTime;
    private float _visibleDuration = 2.5f;
    private bool _visible;

    public WeaponSelectorPanel()
    {
        AddClass( "weapon-selector" );
        StyleSheet.Load( "/ui/weaponselector/weaponselector.scss" );

        SetClass( "visible", false );
        _visible = false;
    }

    public void Bind( WeaponInventoryComponent inventory )
    {
        _inventory = inventory;
        Rebuild();
    }

    public void NotifyInput()
    {
        _lastInputTime = Time.Now;

        if ( !_visible )
        {
            SetClass( "visible", true );
            _visible = true;
        }

        Rebuild();
    }

    public override void Tick()
    {
        base.Tick();

        if ( !_visible ) return;

        if ( Time.Now - _lastInputTime > _visibleDuration )
        {
            SetClass( "visible", false );
            _visible = false;
        }
    }

    public void Rebuild()
    {
        if ( _inventory == null ) return;

        DeleteChildren( true );

        for ( int i = 0; i < _inventory.Slots.Count; i++ )
        {
            var slot = _inventory.Slots[i];
            if ( !slot.HasWeapon ) continue;

            var panel = AddChild<Panel>( "slot" );

            if ( i == _inventory.ActiveIndex )
                panel.AddClass( "active" );

            var number = panel.AddChild<Label>( "slot-number" );
            number.Text = (i + 1).ToString();

            var name = panel.AddChild<Label>( "slot-name" );
            name.Text = slot.Weapon;

            var category = panel.AddChild<Label>( "slot-category" );
            category.Text = slot.Label;
        }
    }
}
