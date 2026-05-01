using Sandbox.UI;
using Sandbox;
using NewRP.Modules.Player;
using NewRP.Framework.Events;
using NewRP.Modules.Player.Events;

namespace NewRP.UI;

public sealed class HudPanel : Panel
{
    private Label Name;
    private Label Job;

    private Panel Bars;

    private Panel HealthBar;
    private Panel HealthFill;

    private Panel ArmorBar;
    private Panel ArmorFill;

    private Label Money;
    private Label Salary;

    public HudPanel()
    {
        StyleSheet.Load("/ui/hud/hudpanel.scss");

        AddClass("hud-float");

        var root = AddChild<Panel>("root");

        // Player Info
        var player = root.AddChild<Panel>("player");
        Name = player.AddChild<Label>("name");
        Job = player.AddChild<Label>("job");

        // Bars container
        Bars = root.AddChild<Panel>("bars");

        // Always exists
        HealthBar = CreateBar(Bars, "hp", out HealthFill);

        // Optional
        ArmorBar = CreateBar(Bars, "ap", out ArmorFill);

        // Economy
        var econ = root.AddChild<Panel>("economy");
        Money = econ.AddChild<Label>("money");
        Salary = econ.AddChild<Label>("salary");

        EventBus.Subscribe<PlayerStateChangedEvent>(OnStateChanged);
    }

    private Panel CreateBar(Panel parent, string cls, out Panel fill)
    {
        var bar = parent.AddChild<Panel>($"bar {cls}");
        fill = bar.AddChild<Panel>("fill");
        return bar;
    }

    private void OnStateChanged(PlayerStateChangedEvent ev)
    {
        var data = ev.Player?.Data;
        if (data == null) return;

        UIRegistry.Destroy<JobTransitionPanel>();

        Name.Text = ev.Player.Network?.Owner?.DisplayName ?? "Player";
        Job.Text = data.CurrentJob?.Name ?? "Unknown";

        var accent = Color.Parse(data.CurrentJob?.AccentColorHex ?? "#6CB6FF");
        Job.Style.FontColor = accent;

        // HEALTH (always visible)
        HealthFill.Style.Width = Length.Percent(data.Health);

        // ARMOR (only if > 0)
        if (data.Armor > 0)
        {
            ArmorBar.Style.Display = DisplayMode.Flex;
            ArmorFill.Style.Width = Length.Percent(data.Armor);
        }
        else
        {
            ArmorBar.Style.Display = DisplayMode.None;
        }

        // ECONOMY
        Money.Text = $"${data.GetMoney():N0}";
        Salary.Text = $"+${data.CurrentJob?.Salary}/hr";
    }
}