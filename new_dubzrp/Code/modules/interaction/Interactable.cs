using NewRP.Modules.Player;

namespace NewRP.Modules.Interaction;

public interface IInteractable
{
    bool CanInteract(PlayerComponent player);
    string GetInteractionText(PlayerComponent player);
    void Interact(PlayerComponent player);
}