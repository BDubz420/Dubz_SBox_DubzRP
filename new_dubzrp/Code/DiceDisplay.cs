using Sandbox;
using Sandbox.UI;

/// <summary>
/// DiceDisplay: Component that displays the dice number on a WorldPanel.
/// Add this to a GameObject with a WorldPanel component.
/// </summary>
public class DiceDisplay : Component
{
	[Property]
	public Dice DiceComponent { get; set; }

	private Sandbox.WorldPanel worldPanel;
	private DiceDisplayPanel displayPanel;

	protected override void OnStart()
	{
		base.OnStart();

		// Get the WorldPanel component
		worldPanel = GameObject.Components.Get<Sandbox.WorldPanel>();
		if ( worldPanel == null )
		{
			Log.Warning( "DiceDisplay: No WorldPanel component found!" );
			return;
		}

		// Create the UI panel
		displayPanel = new DiceDisplayPanel();
		// Note: WorldPanel content should be set up in the editor
		// displayPanel will be used for programmatic updates if needed

		UpdateDisplay();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		if ( DiceComponent != null && displayPanel != null )
		{
			displayPanel.UpdateNumber( DiceComponent.CurrentNumber );
		}
	}

	/// <summary>
	/// Simple UI panel for displaying the dice number
	/// </summary>
	public class DiceDisplayPanel : Panel
	{
		private Label numberLabel;

		public DiceDisplayPanel()
		{
			Style.Width = Length.Percent( 100 );
			Style.Height = Length.Percent( 100 );
			Style.AlignItems = Align.Center;
			Style.JustifyContent = Justify.Center;
			Style.BackgroundColor = Color.FromRgba( 0x00000000 ); // Transparent

			numberLabel = new Label();
			numberLabel.Parent = this;
			numberLabel.Style.FontSize = Length.Pixels( 128 );
			numberLabel.Style.FontColor = Color.White;
			numberLabel.Style.FontWeight = 900;
			numberLabel.Style.TextAlign = TextAlign.Center;
			numberLabel.Style.TextShadow = new ShadowList
			{
				new Shadow
				{
					Blur = 8,
					Color = Color.Black,
					OffsetX = 2,
					OffsetY = 2
				}
			};
			numberLabel.Text = "1";
		}

		public void UpdateNumber( int number )
		{
			if ( numberLabel != null )
			{
				numberLabel.Text = number.ToString();
			}
		}
	}
}
