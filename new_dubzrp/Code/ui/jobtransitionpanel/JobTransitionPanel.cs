using Sandbox.UI;
using Sandbox;

namespace NewRP.UI;

public sealed class JobTransitionPanel : Panel
{
    private Label _label;

    public JobTransitionPanel()
    {
        StyleSheet.Load("/ui/jobtransitionpanel/jobtransition.scss");

        AddClass("job-transition");

        _label = AddChild<Label>("text");
        _label.Text = "Changing Job...";
    }

    public void SetText(string text)
    {
        _label.Text = text;
    }
}