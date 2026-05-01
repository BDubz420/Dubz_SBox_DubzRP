using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.SpawnMenu;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.UI;

public sealed class SpawnMenuPanel : Panel
{
    private Panel _sidebar;
    private Panel _content;
    private string _activeTab = "Props";

    public SpawnMenuPanel()
    {
        StyleSheet.Load( "/ui/spawnmenu/spawnmenu.scss" );
        AddClass( "spawn-menu" );
        Style.PointerEvents = PointerEvents.All;

        var overlay = AddChild<Panel>( "overlay" );
        var window = overlay.AddChild<Panel>( "window" );

        var header = window.AddChild<Panel>( "header" );
        header.AddChild<Label>( "title" ).Text = "Spawn Menu";
        var close = header.AddChild<Button>( "close" );
        close.AddEventListener( "onclick", () => Delete() );

        var body = window.AddChild<Panel>( "body" );

        _sidebar = body.AddChild<Panel>( "sidebar" );
        _content = body.AddChild<Panel>( "content-area" );

        AddSidebarButton( "Props" );
        AddSidebarButton( "Vehicles" );
        AddSidebarButton( "NPCs" );
        AddSidebarButton( "Entities" );
        AddSidebarButton( "Tools" );

        ShowTab( "Props" );
    }

    private void AddSidebarButton( string tab )
    {
        var btn = _sidebar.AddChild<Button>( "tab-btn" );
        btn.AddChild<Label>().Text = tab;
        btn.AddEventListener( "onclick", () =>
        {
            _activeTab = tab;
            RefreshSidebarActive();
            ShowTab( tab );
        } );
    }

    private void RefreshSidebarActive()
    {
        foreach ( var c in _sidebar.Children )
        {
            var label = c.Children.FirstOrDefault() as Label;
            c.SetClass( "active", label?.Text == _activeTab );
        }
    }

    private void ShowTab( string tab )
    {
        _content.DeleteChildren();
        RefreshSidebarActive();

        if ( tab == "Tools" )
        {
            ShowToolsList();
            return;
        }

        var items = SpawnMenuRegistry.GetItems( tab );
        var grid = _content.AddChild<Panel>( "item-grid" );

        foreach ( var item in items )
        {
            var card = grid.AddChild<Panel>( "item-card" );
            var name = card.AddChild<Label>( "name" );
            name.Text = item.Name;

            card.AddEventListener( "onclick", () =>
            {
                SpawnItem( item );
            } );
        }

        if ( !items.Any() )
        {
            _content.AddChild<Label>( "empty-text" ).Text = "No items in this category";
        }
    }

    private void ShowToolsList()
    {
        foreach ( var tool in ToolRegistry.All )
        {
            var row = _content.AddChild<Panel>( "tool-row" );

            var info = row.AddChild<Panel>( "tool-info" );
            info.AddChild<Label>( "tool-name" ).Text = tool.Name;
            info.AddChild<Label>( "tool-desc" ).Text = tool.Description;

            row.AddEventListener( "onclick", () =>
            {
                NotificationManager.Info( $"Equipped: {tool.Name}" );
            } );
        }
    }

    private void SpawnItem( SpawnableItem item )
    {
        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );

        if ( player == null ) return;

        var cam = Scene.Camera;
        if ( cam == null ) return;

        var trace = Scene.Trace
            .Ray( cam.WorldPosition, cam.WorldPosition + cam.WorldRotation.Forward * 2000f )
            .IgnoreGameObject( player.GameObject )
            .Run();

        var spawnPos = trace.Hit ? trace.HitPosition + Vector3.Up * 10f : cam.WorldPosition + cam.WorldRotation.Forward * 300f;
        PropSpawner.SpawnProp( Scene, item.ModelPath, spawnPos, Rotation.Identity );
    }
}
