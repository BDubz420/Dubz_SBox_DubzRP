using Sandbox;
using NewRP.Framework.Events;
using NewRP.Modules.Player.Events;
using WorldPanel = Sandbox.WorldPanel;

namespace NewRP.Modules.Player;

public sealed class NameTagComponent : Component
{
    [Property] public WorldPanel TargetPanel { get; set; }

    private NameTagPanel _panel;
    private PlayerComponent _player;

    protected override void OnStart()
    {
        if (!IsProxy)
            return;

        if (TargetPanel == null)
        {
            Log.Error("[NameTag] No WorldPanel assigned");
            return;
        }

        _panel = new NameTagPanel(TargetPanel);
        _player = Components.Get<PlayerComponent>();

        EventBus.Subscribe<PlayerStateChangedEvent>(OnStateChanged);

        UpdateDisplay();
    }

    private void OnStateChanged(PlayerStateChangedEvent ev)
    {
        if (ev.Player != _player)
            return;

        UpdateDisplay();
    }

    protected override void OnUpdate()
    {
        if (TargetPanel == null)
            return;

        var cam = Scene.Camera;
        if (cam == null)
            return;

        var dir = (cam.WorldPosition - TargetPanel.WorldPosition).Normal;
        TargetPanel.WorldRotation = Rotation.LookAt(dir);
    }

    private void UpdateDisplay()
    {
        if (_panel == null || _player == null)
            return;

        var name = _player.Network?.Owner?.DisplayName ?? "Player";
        var job = _player.Data?.CurrentJob?.Name ?? "";

        _panel.SetText(name, job);

        var colorHex = _player.Data?.CurrentJob?.AccentColorHex;

        if (!string.IsNullOrEmpty(colorHex))
        {
            var parsed = Color.Parse(colorHex);

            if (parsed.HasValue)
            {
                _panel.SetJobColor(parsed.Value);
            }
        }
    }
}