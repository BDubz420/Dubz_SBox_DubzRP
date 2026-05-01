using Sandbox;
using NewRP.Framework.Core;
using NewRP.Framework.Entities;
using NewRP.Modules.Inventory;
using NewRP.Modules.Interaction;
using NewRP.UI;

namespace NewRP.Modules.Player;

public class PlayerComponent : GameComponent
{
    public string PlayerName { get; private set; }

    public PlayerData Data { get; set; }

    private HandInteractionComponent _hand;

    [Property] public WeaponInventoryComponent Inventory { get; set; }

    private void OnWeaponChanged(int index)
    {
        if (Inventory == null)
            return;

        if (index < 0 || index >= Inventory.Slots.Count)
            return;

        var slot = Inventory.Slots[index];

        if (_hand == null)
            return;

        _hand.Enabled = slot.Weapon == "Hands";
    }

    protected override void OnStart()
    {
        PlayerName = GameObject.Name;

        Data = PlayerData.Load(this);

        Inventory ??= Components.GetOrCreate<WeaponInventoryComponent>();

        Components.GetOrCreate<UIInputComponent>();

        BootLog.Info($"PlayerComponent attached to {PlayerName}");

        Components.GetOrCreate<FallDamageComponent>();
        Components.GetOrCreate<NameTagComponent>();

        PlayerModule.Register(this);

        if (IsProxy)
            return;

        _hand = Components.GetOrCreate<HandInteractionComponent>();
        _hand.Enabled = false;

        Inventory.OnWeaponChanged += OnWeaponChanged;

        if (Inventory.ActiveIndex >= 0 && Inventory.ActiveIndex < Inventory.Slots.Count)
        {
            OnWeaponChanged(Inventory.ActiveIndex);
        }

    }

    protected override void OnDestroy()
    {
        PlayerModule.Unregister(this);
    }

    protected override void OnUpdate()
    {
        if (IsProxy)
            return;

        if (Inventory == null)
            return;

        var hand = Components.Get<HandInteractionComponent>();

        if (hand == null)
            return;

        if (Inventory.ActiveIndex < 0 || Inventory.ActiveIndex >= Inventory.Slots.Count)
            return;

        var slot = Inventory.Slots[Inventory.ActiveIndex];

        hand.Enabled = slot.Weapon == "Hands";
    }
}