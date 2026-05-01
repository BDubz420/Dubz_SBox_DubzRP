using NewRP.Framework.Core;
using NewRP.Framework.Modules;
using NewRP.Modules.Player;

namespace NewRP.Modules.Economy;

public class EconomyModule : GameModule
{
    private float _timer = 0f;
    private const float PAYDAY_INTERVAL = 30f;

    protected override void Start()
    {
        BootLog.Module(Id, "Economy system started");
    }

    public void Update(float delta)
    {
        if (!Sandbox.Networking.IsHost)
            return;

        _timer += delta;

        if (_timer >= PAYDAY_INTERVAL)
        {
            _timer = 0f;
            RunPayday();
        }
    }

    private void RunPayday()
    {
        BootLog.Info("💰 PAYDAY");

        foreach (var player in PlayerModule.All)
        {
            var data = player.Data;

            if (data?.CurrentJob == null)
                continue;

            var salary = data.CurrentJob.Salary;

            if (salary <= 0)
                continue;

            data.AddMoney(salary);

            BootLog.Info($"[Payday] {player.PlayerName} +${salary}");
        }
    }
}