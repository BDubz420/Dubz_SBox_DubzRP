using Sandbox;
using Sandbox.UI;
using WorldPanel = Sandbox.WorldPanel;

namespace NewRP.Modules.Player;

public sealed class NameTagPanel
{
    private readonly WorldPanel _worldPanel;
    private readonly Panel _root;
    private readonly Label _name;
    private readonly Label _job;

    public NameTagPanel(WorldPanel worldPanel)
    {
        _worldPanel = worldPanel;

        _root = new Panel();
        _root.StyleSheet.Load("/ui/world/nametag.scss");
        _root.AddClass("nametag");

        _name = _root.AddChild<Label>("name");
        _job = _root.AddChild<Label>("job");

        _worldPanel.GetPanel().AddChild(_root);
    }

    public void SetText(string name, string job)
    {
        _name.Text = name;
        _job.Text = job;
    }

    public void SetJobColor(Color color)
    {
        _job.Style.FontColor = color;
    }
}