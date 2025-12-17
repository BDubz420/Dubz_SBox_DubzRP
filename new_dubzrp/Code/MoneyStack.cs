using Sandbox;
using Sandbox.UI;
using System.Linq;

/// <summary>
/// MoneyStack: A useable world object that gives money when picked up.
/// Displays its value on two sides via attached world panels.
/// Now uses InteractableEntity system for consistency.
/// </summary>
public class MoneyStack : Component
{
    [Property]
    public int Value { get; set; } = 100;

    [Property, Title( "Display Panels" )]
    public GameObject LeftPanel { get; set; }

    [Property]
    public GameObject RightPanel { get; set; }

    protected override void OnStart()
    {
        base.OnStart();
        UpdatePanelDisplays();
        
        // Auto-setup InteractableEntity if it doesn't exist
        var interactable = GameObject.Components.Get<InteractableEntity>();
        if ( interactable == null )
        {
            interactable = GameObject.Components.Create<InteractableEntity>();
            interactable.DisplayName = $"${Value}";
            interactable.Description = "Cash money";
            interactable.CanPickup = true;
            interactable.CanGrabWithHands = false; // Money goes directly to wallet, not hands
            interactable.EntityTags = new System.Collections.Generic.List<string> { "money", "cash" };
        }
        
        Log.Info( $"MoneyStack created: ${Value}" );
    }

    private void UpdatePanelDisplays()
    {
        UpdatePanelText( LeftPanel );
        UpdatePanelText( RightPanel );
    }

    private void UpdatePanelText( GameObject panelGO )
    {
        if ( panelGO == null )
            return;

        // WorldPanels in s&box need their content set up in the editor
        // The panel content is rendered automatically
        // Just log that we have the value ready
        Log.Info( $"MoneyStack value: ${Value}" );
    }

    /// <summary>
    /// Called when a player presses E on this money stack.
    /// </summary>
    public void Pickup( Player player )
    {
        if ( player == null )
            return;

        var wallet = player.GameObject?.Components?.Get<Wallet>();
        if ( wallet == null )
        {
            Log.Warning( "MoneyStack.Pickup: Player has no Wallet component" );
            return;
        }

        wallet.AddMoney( Value );
        Log.Info( $"Player picked up money stack worth ${Value}" );

        // Destroy this object
        GameObject.Destroy();
    }
}


