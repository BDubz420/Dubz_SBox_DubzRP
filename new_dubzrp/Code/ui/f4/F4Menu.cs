using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.Jobs;
using NewRP.Modules.Player;

namespace NewRP.UI;

public sealed class F4Menu : Panel
{
    private Panel Content;
    private Panel Sidebar;

    public F4Menu()
    {
        StyleSheet.Load("/ui/f4/f4menu.scss");

        AddClass("f4-framework");
        Style.PointerEvents = PointerEvents.All;

        var overlay = AddChild<Panel>("overlay");

        var window = overlay.AddChild<Panel>("window");

        // HEADER
        var header = window.AddChild<Panel>("header");
        header.AddChild<Label>("title").Text = "City Management";

        var close = header.AddChild<Button>("close");
        close.AddEventListener("onclick", () => Delete());

        // BODY
        var body = window.AddChild<Panel>("body");

        Sidebar = body.AddChild<Panel>("sidebar");
        Content = body.AddChild<Panel>("content");

        CreateTab("Jobs", ShowJobs);
        CreateTab("Shop", ShowShop);
        CreateTab("Rules", ShowRules);
        CreateTab("Players", ShowPlayers);

        ShowJobs();
    }

    private void CreateTab(string name, System.Action onClick)
    {
        var btn = Sidebar.AddChild<Button>("tab");
        btn.AddChild<Label>("text").Text = name;

        btn.AddEventListener("onclick", () =>
        {
            ClearActiveTabs();
            btn.SetClass("active", true);
            onClick();
        });
    }

    private void ClearActiveTabs()
    {
        foreach (var child in Sidebar.Children)
            child.SetClass("active", false);
    }

    private void ShowJobs()
    {
        Content.DeleteChildren();

        var layout = Content.AddChild<Panel>("split");

        var list = layout.AddChild<Panel>("list");
        var details = layout.AddChild<Panel>("details");

        foreach (var job in JobRegistry.All)
        {
            var row = list.AddChild<Panel>("row job");

            var accent = row.AddChild<Panel>("accent");

            if (!string.IsNullOrEmpty(job.AccentColorHex))
                accent.Style.BackgroundColor = Color.Parse(job.AccentColorHex);

            row.AddChild<Label>("name").Text = job.Name;
            row.AddChild<Label>("salary").Text = $"${job.Salary}/hr";

            row.AddEventListener("onclick", () =>
            {
                ShowJobDetails(details, job);
            });
        }
    }

    private void ShowJobDetails(Panel panel, Job job)
    {
        panel.DeleteChildren();

        var header = panel.AddChild<Panel>("job-header");
        header.AddChild<Label>("title").Text = job.Name;
        header.AddChild<Label>("salary").Text = $"${job.Salary}/hr";

        var desc = panel.AddChild<Label>("description");
        desc.Text = "Job description goes here.";

        var btn = panel.AddChild<Button>("action");
        btn.AddChild<Label>().Text = "Become Job";

        btn.AddEventListener("onclick", async () =>
        {
            var player = Scene.GetAllComponents<PlayerComponent>()
                .FirstOrDefault(p => p.GameObject.Network.Owner == Connection.Local);

            if (player?.Data == null)
                return;

            if (player.Data.CurrentJob == job)
                return;

            btn.SetClass("loading", true);

            UIRegistry.Destroy<F4Menu>();

            var transition = UIRegistry.Create<JobTransitionPanel>(UILayer.Overlay);
            transition.SetText($"Switching to {job.Name}...");

            await Task.Delay(1200);

            player.Data.RequestSetJob(job);
        });
    }

    private void ShowShop()
    {
        Content.DeleteChildren();
        Content.AddChild<Label>("placeholder").Text = "Shop coming soon";
    }

    private void ShowRules()
    {
        Content.DeleteChildren();
        Content.AddChild<Label>("placeholder").Text = "Rules coming soon";
    }

    private void ShowPlayers()
    {
        Content.DeleteChildren();

        var list = Content.AddChild<Panel>("list");

        foreach (var player in PlayerModule.All)
        {
            var row = list.AddChild<Panel>("row player");

            row.AddChild<Label>("name").Text = player.PlayerName;
            row.AddChild<Label>("job").Text = player.Data.CurrentJob?.Name ?? "None";
            row.AddChild<Label>("ping").Text = "42";
        }
    }
}