using Sandbox;
using System.Linq;
using NewRP.Modules.Player;
using NewRP.UI;

namespace NewRP.Modules.Interaction;

public sealed class InteractionRunner : Component
{
    private InteractionPromptPanel _panel;

    protected override void OnStart()
    {
        if (IsProxy)
            return;

        _panel = UIRegistry.Create<InteractionPromptPanel>(UILayer.Overlay);
        _panel.SetVisible(false);
    }

    protected override void OnUpdate()
    {
        if (IsProxy)
            return;

        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault(p => p.GameObject.Network.Owner == Connection.Local);

        if (player == null)
        {
            _panel?.SetVisible(false);
            return;
        }

        var cam = Scene.Camera;
        if (cam == null)
        {
            _panel?.SetVisible(false);
            return;
        }

        var trace = Scene.Trace
            .Ray(
                cam.WorldPosition,
                cam.WorldPosition + cam.WorldRotation.Forward * 200f
            )
            .IgnoreGameObject(player.GameObject)
            .Run();

        if (!trace.Hit)
        {
            _panel.SetVisible(false);
            return;
        }

        var hitObject = trace.GameObject;

        var interactable = hitObject.Components.GetAll<IInteractable>().FirstOrDefault();

        if (interactable == null && hitObject.Parent != null)
        {
            interactable = hitObject.Parent.Components.GetAll<IInteractable>().FirstOrDefault();
        }

        if (interactable == null)
        {
            _panel.SetVisible(false);
            return;
        }

        var dist = (player.GameObject.WorldPosition - trace.HitPosition).Length;

        if (dist > 120f || !interactable.CanInteract(player))
        {
            _panel.SetVisible(false);
            return;
        }

        _panel.SetText(interactable.GetInteractionText(player));
        _panel.SetVisible(true);

        if (Input.Pressed("use"))
        {
            interactable.Interact(player);
        }
    }
}