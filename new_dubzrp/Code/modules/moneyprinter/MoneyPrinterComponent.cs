using Sandbox;
using NewRP.Modules.Player;
using NewRP.Modules.Interaction;

namespace NewRP.Modules.MoneyPrinter;

public sealed class MoneyPrinterComponent : Component, IInteractable
{
    [Property] public int PrintAmount { get; set; } = 5;
    [Property] public float PrintInterval { get; set; } = 2f;

    [Property] public WorldPanel Screen { get; set; }

    private int _storedMoney;
    private float _nextPrintTime;

    private MoneyPrinterPanel _panel;

    protected override void OnStart()
    {
        if (IsProxy)
            return;

        if (Screen != null)
        {
            _panel = new MoneyPrinterPanel(Screen);
        }
    }

    protected override void OnUpdate()
    {
        if (Time.Now >= _nextPrintTime)
        {
            _nextPrintTime = Time.Now + PrintInterval;
            _storedMoney += PrintAmount;
        }

        if (_panel != null)
        {
            _panel.SetAmount(_storedMoney);
        }
    }

    public bool CanInteract(PlayerComponent player)
    {
        return _storedMoney > 0;
    }

    public string GetInteractionText(PlayerComponent player)
    {
        return $"Press E to collect (${_storedMoney})";
    }

    public void Interact(PlayerComponent player)
    {
        if (_storedMoney <= 0)
            return;

        player.Data.AddMoney(_storedMoney);
        _storedMoney = 0;
    }
}