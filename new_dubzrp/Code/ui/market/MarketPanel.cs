using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.Market;
using NewRP.Modules.Player;

namespace NewRP.UI;

public sealed class MarketPanel : Panel
{
    private Panel _sidebar;
    private Panel _content;
    private Panel _details;
    private string _activeCategory;

    public MarketPanel()
    {
        StyleSheet.Load( "/ui/market/market.scss" );
        AddClass( "market-panel" );
        Style.PointerEvents = PointerEvents.All;

        var overlay = AddChild<Panel>( "overlay" );
        var window = overlay.AddChild<Panel>( "window" );

        var header = window.AddChild<Panel>( "header" );
        header.AddChild<Label>( "title" ).Text = "Market";
        var close = header.AddChild<Button>( "close" );
        close.AddEventListener( "onclick", () => UIRegistry.Destroy<MarketPanel>() );

        var body = window.AddChild<Panel>( "body" );
        _sidebar = body.AddChild<Panel>( "sidebar" );
        _content = body.AddChild<Panel>( "item-list" );
        _details = body.AddChild<Panel>( "item-details" );

        foreach ( var cat in MarketRegistry.Categories )
        {
            var btn = _sidebar.AddChild<Button>( "tab" );
            btn.AddChild<Label>( "text" ).Text = cat;
            btn.AddEventListener( "onclick", () =>
            {
                ClearActiveTabs();
                btn.SetClass( "active", true );
                ShowCategory( cat );
            } );
        }

        var firstCat = MarketRegistry.Categories.FirstOrDefault();
        if ( firstCat != null )
            ShowCategory( firstCat );
    }

    private void ClearActiveTabs()
    {
        foreach ( var child in _sidebar.Children )
            child.SetClass( "active", false );
    }

    private void ShowCategory( string category )
    {
        _activeCategory = category;
        _content.DeleteChildren();
        _details.DeleteChildren();

        foreach ( var item in MarketRegistry.GetByCategory( category ) )
        {
            var row = _content.AddChild<Panel>( "item-row" );

            var info = row.AddChild<Panel>( "info" );
            info.AddChild<Label>( "name" ).Text = item.Name;
            info.AddChild<Label>( "price" ).Text = $"${item.Price}";

            row.AddEventListener( "onclick", () => ShowItemDetails( item ) );
        }
    }

    private void ShowItemDetails( MarketItem item )
    {
        _details.DeleteChildren();

        _details.AddChild<Label>( "detail-name" ).Text = item.Name;
        _details.AddChild<Label>( "detail-price" ).Text = $"${item.Price}";
        _details.AddChild<Label>( "detail-desc" ).Text = item.Description;
        _details.AddChild<Label>( "detail-category" ).Text = item.Category;

        var buyBtn = _details.AddChild<Button>( "buy-btn" );
        buyBtn.AddChild<Label>().Text = "Purchase";
        buyBtn.AddEventListener( "onclick", () =>
        {
            var player = Scene.GetAllComponents<PlayerComponent>()
                .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );

            if ( player == null ) return;

            MarketService.TryPurchase( player, item );
        } );
    }
}
