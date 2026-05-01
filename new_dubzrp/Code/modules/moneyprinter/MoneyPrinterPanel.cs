using Sandbox;
using Sandbox.UI;
using WorldPanel = Sandbox.WorldPanel;

namespace NewRP.Modules.MoneyPrinter;

public sealed class MoneyPrinterPanel
{
    private readonly WorldPanel _worldPanel;
    private readonly Panel _root;
    private readonly Label _label;

    public MoneyPrinterPanel(WorldPanel worldPanel)
    {
        _worldPanel = worldPanel;

        _root = new Panel();
        _root.StyleSheet.Load("/ui/world/moneyprinter.scss");
        _root.AddClass("money-printer");

        _label = _root.AddChild<Label>("amount");

        _worldPanel.GetPanel().AddChild(_root);
    }

    public void SetAmount(int amount)
    {
        _label.Text = $"${amount}";
    }
}