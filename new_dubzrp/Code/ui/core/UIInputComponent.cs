using Sandbox;
using NewRP.Modules.Player;
using NewRP.Modules.Inventory;
using NewRP.Modules.Chat;
using NewRP.Modules.Admin;

namespace NewRP.UI;

public sealed class UIInputComponent : Component
{
    private WeaponSelectorPanel _weaponUI;
    private WeaponInventoryComponent _inventory;
    private ChatPanel _chatPanel;
    private NotificationPanel _notificationPanel;
    private JobVotePanel _jobVotePanel;

    private float _nextScrollTime;

    protected override void OnStart()
    {
        if ( IsProxy )
            return;

        var player = Components.Get<PlayerComponent>();
        if ( player == null ) return;

        _inventory = player.Inventory;
        if ( _inventory == null ) return;

        _weaponUI = UIRegistry.Create<WeaponSelectorPanel>( UILayer.Overlay );
        _weaponUI.Bind( _inventory );

        _chatPanel = UIRegistry.Create<ChatPanel>( UILayer.Hud );
        _notificationPanel = UIRegistry.Create<NotificationPanel>( UILayer.Overlay );
        _jobVotePanel = UIRegistry.Create<JobVotePanel>( UILayer.Overlay );

        Log.Info( "[UIInput] Ready" );
    }

    protected override void OnUpdate()
    {
        if ( IsProxy || _inventory == null )
            return;

        // F4 - Main Menu
        if ( Input.Pressed( "Score" ) )
        {
            UIRegistry.Toggle<F4Menu>( UILayer.Menu );
        }

        // Chat toggle (Enter/Return key via "Chat" action or Y key)
        if ( Input.Pressed( "Chat" ) )
        {
            if ( _chatPanel != null )
            {
                _chatPanel.Toggle();
            }
        }

        // Q - Spawn Menu
        if ( Input.Pressed( "menu" ) )
        {
            UIRegistry.Toggle<SpawnMenuPanel>( UILayer.Menu );
        }

        // Admin Panel (F2 or mapped to "flashlight")
        if ( Input.Pressed( "Flashlight" ) )
        {
            var player = Components.Get<PlayerComponent>();
            if ( player != null && AdminService.IsAdmin( player ) )
            {
                UIRegistry.Toggle<AdminPanel>( UILayer.Menu );
            }
        }

        // Market (F3 or mapped to "view" action)
        if ( Input.Pressed( "View" ) )
        {
            UIRegistry.Toggle<MarketPanel>( UILayer.Menu );
        }

        // Skip weapon input if chat is open
        if ( _chatPanel != null && _chatPanel.IsOpen )
            return;

        // Weapon slots (1-8)
        bool usedInput = false;
        if ( Input.Pressed( "Slot1" ) ) { _inventory.SetActive( 0 ); usedInput = true; }
        if ( Input.Pressed( "Slot2" ) ) { _inventory.SetActive( 1 ); usedInput = true; }
        if ( Input.Pressed( "Slot3" ) ) { _inventory.SetActive( 2 ); usedInput = true; }
        if ( Input.Pressed( "Slot4" ) ) { _inventory.SetActive( 3 ); usedInput = true; }
        if ( Input.Pressed( "Slot5" ) ) { _inventory.SetActive( 4 ); usedInput = true; }
        if ( Input.Pressed( "Slot6" ) ) { _inventory.SetActive( 5 ); usedInput = true; }
        if ( Input.Pressed( "Slot7" ) ) { _inventory.SetActive( 6 ); usedInput = true; }
        if ( Input.Pressed( "Slot8" ) ) { _inventory.SetActive( 7 ); usedInput = true; }

        float scroll = Input.MouseWheel.y;

        if ( scroll != 0 && Time.Now >= _nextScrollTime )
        {
            _nextScrollTime = Time.Now + 0.15f;

            if ( scroll > 0 )
                _inventory.Next();
            else
                _inventory.Previous();

            usedInput = true;
        }

        if ( usedInput && _weaponUI != null )
        {
            _weaponUI.NotifyInput();
            _weaponUI.Rebuild();
        }
    }
}
