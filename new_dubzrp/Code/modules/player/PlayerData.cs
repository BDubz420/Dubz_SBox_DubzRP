using Sandbox;
using NewRP.Framework.Core;
using NewRP.Framework.Events;
using NewRP.Modules.Jobs;
using NewRP.Modules.Player.Events;
using System.Text.Json;

namespace NewRP.Modules.Player;

public class PlayerData
{
    private PlayerComponent _owner;

    public float Health { get; private set; }
    public float MaxHealth { get; private set; }

    public float Armor { get; private set; }
    public float MaxArmor { get; private set; }

    public bool IsDead => Health <= 0f;
    public bool IsGodMode { get; private set; }

    public Job CurrentJob { get; private set; }
    public Job PendingJob { get; private set; }

    private int Wallet = 0;

    public void SetGodMode( bool enabled )
    {
        IsGodMode = enabled;
    }

    public void ClearPendingJob()
    {
        PendingJob = null;
    }

    public PlayerData( PlayerComponent owner, float maxHealth = 100f, float maxArmor = 100f )
    {
        _owner = owner;
        MaxHealth = maxHealth;
        MaxArmor = maxArmor;

        Health = maxHealth;
        Armor = 0f;
    }

    public void SetOwner( PlayerComponent newOwner )
    {
        _owner = newOwner;
    }

    private string GetSavePath()
    {
        if ( _owner == null )
            return "player_local.json";

        var ownerConnection = _owner.Network?.Owner;

        if ( ownerConnection == null )
            return "player_local.json";

        long steamId = ownerConnection.SteamId;

        if ( steamId <= 0 )
            return "player_local.json";

        return $"player_{steamId}.json";
    }

    public void Save()
    {
        try
        {
            if (_owner == null || !_owner.GameObject.IsValid())
                return;

            var ownerConnection = _owner.Network?.Owner;

            if (ownerConnection == null)
                return;

            var data = new SaveData
            {
                Wallet = Wallet
            };

            var json = JsonSerializer.Serialize(data);
            FileSystem.Data.WriteAllText(GetSavePath(), json);
        }
        catch (System.Exception e)
        {
            BootLog.Warning($"[PlayerData] Save failed: {e.Message}");
        }
    }

    public static PlayerData Load( PlayerComponent owner )
    {
        try
        {
            var playerData = new PlayerData( owner );

            var path = playerData.GetSavePath();

            if ( !FileSystem.Data.FileExists( path ) )
                return playerData;

            var json = FileSystem.Data.ReadAllText( path );

            if ( string.IsNullOrWhiteSpace( json ) )
                return playerData;

            var data = JsonSerializer.Deserialize<SaveData>( json );

            if ( data == null )
                return playerData;

            playerData.Wallet = data.Wallet;
            playerData.Health = data.Health <= 0f ? playerData.MaxHealth : data.Health;
            playerData.Armor = data.Armor;

            return playerData;
        }
        catch ( System.Exception e )
        {
            BootLog.Warning( $"[PlayerData] Load failed: {e.Message}" );
            return new PlayerData( owner );
        }
    }

    private class SaveData
    {
        public int Wallet { get; set; }
        public float Health { get; set; }
        public float Armor { get; set; }
    }

    private void RequestJobRespawn()
    {
        if ( !Networking.IsHost )
            return;

        if ( _owner == null || !_owner.GameObject.IsValid() )
            return;

        BootLog.Info( $"[Job] Requesting respawn for {_owner.PlayerName} as {CurrentJob?.Name}" );

        EventBus.Publish( new PlayerDiedEvent( _owner ) );
    }

    public void SetJob(Job job)
    {
        CurrentJob = job;

        BootLog.Info($"[PlayerData] Job set → {job?.Name}");

        if (_owner == null)
            return;

        if (_owner.GameObject == null || !_owner.GameObject.IsValid())
            return;

        EventBus.Publish(new PlayerStateChangedEvent(_owner));
    }

    public int GetMoney() => Wallet;

    public void AddMoney( int amount )
    {
        if ( amount <= 0 )
            return;

        Wallet += amount;
        BootLog.Info( $"[Economy] +${amount} → ${Wallet}" );
        PublishStateChanged( "wallet" );
        Save();
    }

    public bool TakeMoney( int amount )
    {
        if ( amount <= 0 )
            return false;

        if ( Wallet < amount )
            return false;

        Wallet -= amount;
        BootLog.Info( $"[Economy] -${amount} → ${Wallet}" );
        PublishStateChanged( "wallet" );
        Save();
        return true;
    }

    public void SetMoney( int amount )
    {
        Wallet = (int)System.Math.Max( amount, 0 );
        PublishStateChanged( "wallet" );
        Save();
    }

    public void SetArmor( float amount )
    {
        Armor = System.Math.Clamp( amount, 0f, MaxArmor );
        BootLog.Info( $"[PlayerData] Armor set → {Armor}/{MaxArmor}" );
        PublishStateChanged( "armor" );
        Save();
    }

    public void AddArmor( float amount )
    {
        if ( amount <= 0f )
            return;

        Armor = System.Math.Clamp( Armor + amount, 0f, MaxArmor );
        BootLog.Info( $"[PlayerData] Armor +{amount} → {Armor}/{MaxArmor}" );
        PublishStateChanged( "armor" );
        Save();
    }

    public void RemoveArmor( float amount )
    {
        if ( amount <= 0f )
            return;

        Armor = System.Math.Clamp( Armor - amount, 0f, MaxArmor );
        BootLog.Info( $"[PlayerData] Armor -{amount} → {Armor}/{MaxArmor}" );
        PublishStateChanged( "armor" );
        Save();
    }

    public void ResetForRespawn( PlayerComponent owner )
    {
        _owner = owner;
        Health = MaxHealth;
        Armor = 0f;

        BootLog.Info( $"[PlayerData] Reset for respawn ({Health}/{MaxHealth} HP, {Armor}/{MaxArmor} Armor)" );
        PublishStateChanged( "respawn" );
        Save();
    }

    public void TakeDamage( float amount )
    {
        if ( !Networking.IsHost )
            return;

        if ( amount <= 0f || IsDead || IsGodMode )
            return;

        var previousHealth = Health;
        var previousArmor = Armor;

        var remainingDamage = amount;

        if ( Armor > 0f )
        {
            var absorbed = System.Math.Min( Armor, remainingDamage );
            Armor -= absorbed;
            remainingDamage -= absorbed;
        }

        if ( remainingDamage > 0f )
        {
            Health = System.Math.Max( 0f, Health - remainingDamage );
        }

        BootLog.Info(
            $"[PlayerData] Damage {amount} " +
            $"(HP {previousHealth} → {Health}, Armor {previousArmor} → {Armor})"
        );

        PublishStateChanged( "damage" );
        EventBus.Publish( new PlayerDamagedEvent( _owner, amount, Health ) );

        Save();

        if ( Health <= 0f )
            OnDeath();
    }

    public void Heal( float amount )
    {
        if ( amount <= 0f || IsDead )
            return;

        var previous = Health;
        Health = System.Math.Min( MaxHealth, Health + amount );

        BootLog.Info( $"[PlayerData] Heal {amount} ({previous} → {Health})" );
        PublishStateChanged( "heal" );
        Save();
    }

    private void OnDeath()
    {
        BootLog.Warning( "[PlayerData] Player died" );

        if ( Networking.IsHost )
            EventBus.Publish( new PlayerDiedEvent( _owner ) );
    }

    private void PublishStateChanged( string reason )
    {
        if ( _owner == null )
            return;

        EventBus.Publish( new PlayerStateChangedEvent( _owner, reason ) );
    }

    public void RequestSetJob( Job job )
    {
        if ( job == null )
            return;

        if ( !Networking.IsHost )
            return;

        if ( CurrentJob?.Id == job.Id )
            return;

        PendingJob = job;
        RequestJobRespawn();
    }
}