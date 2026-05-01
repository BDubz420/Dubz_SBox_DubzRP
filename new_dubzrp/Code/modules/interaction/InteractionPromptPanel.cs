using Sandbox.UI;

namespace NewRP.UI;

public sealed class InteractionPromptPanel : Panel
{
    private Label _label;

    public InteractionPromptPanel()
    {
        StyleSheet.Load("/ui/core/interactionprompt.scss");

        AddClass("interaction");

        _label = AddChild<Label>("text");

        SetVisible(false);
    }

    public void SetText(string text)
    {
        _label.Text = text;
    }

    public void SetVisible(bool visible)
    {
        Style.Display = visible ? DisplayMode.Flex : DisplayMode.None;
    }
}