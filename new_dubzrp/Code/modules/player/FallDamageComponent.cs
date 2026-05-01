using Sandbox;
using System;
using NewRP.Framework.Events;
using NewRP.Modules.Damage;
using System.Threading.Tasks;

namespace NewRP.Modules.Player;

public sealed class FallDamageComponent : Component
{
    private Vector3 _lastPosition;
    private float _fallSpeed;

    protected override void OnStart()
    {
        _lastPosition = GameObject.WorldPosition;
    }

    protected override void OnUpdate()
    {
        if (!Networking.IsHost)
            return;

        var currentPos = GameObject.WorldPosition;
        var delta = currentPos - _lastPosition;

        var verticalSpeed = delta.z / Time.Delta;

        if (verticalSpeed < _fallSpeed)
            _fallSpeed = verticalSpeed;

        if (_fallSpeed < -600f && MathF.Abs(verticalSpeed) < 10f)
        {
            var damage = MathF.Abs(_fallSpeed) * 0.05f;
            damage = MathF.Round(damage);

            var player = Components.Get<PlayerComponent>();

            if (player != null)
            {
                EventBus.Publish(new DamageEvent(player, damage));
                Log.Info($"[FallDamage] {damage} damage ({player.PlayerName})");
            }

            _fallSpeed = 0f;
        }

        if (verticalSpeed > 0)
            _fallSpeed = 0f;

        _lastPosition = currentPos;
    }
}