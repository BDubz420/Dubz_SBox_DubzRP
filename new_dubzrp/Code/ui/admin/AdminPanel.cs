using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.Player;
using NewRP.Modules.Admin;
using NewRP.Modules.Chat;
using NewRP.Modules.Notifications;

namespace NewRP.UI;

public sealed class AdminPanel : Panel
{
    private Panel _playerList;
    private Panel _actionPanel;
    private PlayerComponent _selected;

    public AdminPanel()
    {
        StyleSheet.Load( "/ui/admin/admin.scss" );
        AddClass( "admin-panel" );
        Style.PointerEvents = PointerEvents.All;

        var overlay = AddChild<Panel>( "overlay" );
        var window = overlay.AddChild<Panel>( "window" );

        var header = window.AddChild<Panel>( "header" );
        header.AddChild<Label>( "title" ).Text = "Admin Panel";
        var close = header.AddChild<Button>( "close" );
        close.AddEventListener( "onclick", () => Delete() );

        var body = window.AddChild<Panel>( "body" );

        _playerList = body.AddChild<Panel>( "player-list" );
        _actionPanel = body.AddChild<Panel>( "action-panel" );

        RefreshPlayers();
    }

    private void RefreshPlayers()
    {
        _playerList.DeleteChildren();

        foreach ( var player in PlayerModule.All )
        {
            var row = _playerList.AddChild<Panel>( "player-row" );

            var info = row.AddChild<Panel>( "info" );
            info.AddChild<Label>( "name" ).Text = player.PlayerName ?? "Unknown";
            info.AddChild<Label>( "job" ).Text = player.Data?.CurrentJob?.Name ?? "None";

            row.AddEventListener( "onclick", () => SelectPlayer( player ) );
        }
    }

    private void SelectPlayer( PlayerComponent player )
    {
        _selected = player;
        ShowActions();
    }

    private void ShowActions()
    {
        _actionPanel.DeleteChildren();

        if ( _selected == null ) return;

        _actionPanel.AddChild<Label>( "selected-name" ).Text = _selected.PlayerName ?? "Unknown";

        AddActionButton( "Kick", () =>
        {
            AdminService.KickPlayer( _selected );
            NotificationManager.Info( $"Kicked {_selected.PlayerName}" );
            RefreshPlayers();
        } );

        AddActionButton( "Ban (Permanent)", () =>
        {
            var conn = _selected.Network?.Owner;
            if ( conn != null )
            {
                AdminService.Ban( conn.SteamId, "Banned via admin panel" );
                AdminService.KickPlayer( _selected );
                NotificationManager.Info( $"Banned {_selected.PlayerName}" );
                RefreshPlayers();
            }
        } );

        AddActionButton( "Toggle Noclip", () =>
        {
            var noclip = _selected.GameObject.Components.Get<NoclipController>();
            bool enabling = noclip == null || !noclip.Enabled;
            AdminService.SetNoclip( _selected, enabling );
            NotificationManager.Info( $"Noclip {(enabling ? "on" : "off")} for {_selected.PlayerName}" );
        } );

        AddActionButton( "Toggle God Mode", () =>
        {
            if ( _selected?.Data == null ) return;
            bool enabling = !_selected.Data.IsGodMode;
            AdminService.GodMode( _selected, enabling );
            NotificationManager.Info( $"God mode {(enabling ? "on" : "off")} for {_selected.PlayerName}" );
        } );

        AddActionButton( "Bring Here", () =>
        {
            var local = Scene.GetAllComponents<PlayerComponent>()
                .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );
            if ( local != null )
                _selected.GameObject.WorldPosition = local.GameObject.WorldPosition + local.GameObject.WorldRotation.Forward * 100f;
        } );

        AddActionButton( "Go To", () =>
        {
            var local = Scene.GetAllComponents<PlayerComponent>()
                .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );
            if ( local != null )
                local.GameObject.WorldPosition = _selected.GameObject.WorldPosition + Vector3.Up * 10f;
        } );

        AddActionButton( "Give $1000", () =>
        {
            _selected.Data?.AddMoney( 1000 );
            NotificationManager.Info( $"Gave $1000 to {_selected.PlayerName}" );
        } );
    }

    private void AddActionButton( string label, System.Action onClick )
    {
        var btn = _actionPanel.AddChild<Button>( "action-btn" );
        btn.AddChild<Label>().Text = label;
        btn.AddEventListener( "onclick", () => onClick() );
    }
}
