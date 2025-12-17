public class Wallet : Component
{
    [Sync, Property]
    public int Money { get; set; } = 0;

    [Sync, Property]
    public int ATMBalance { get; set; } = 0;

    public void AddMoney( int amount )
    {
        Money += amount;
    }

    public void RemoveMoney( int amount )
    {
        Money = System.Math.Max( 0, Money - amount );
    }

    public void DepositToATM( int amount )
    {
        if ( RemoveMoneyIfAvailable( amount ) )
        {
            ATMBalance += amount;
        }
    }

    public void WithdrawFromATM( int amount )
    {
        if ( ATMBalance >= amount )
        {
            ATMBalance -= amount;
            AddMoney( amount );
        }
    }

    public bool RemoveMoneyIfAvailable( int amount )
    {
        if ( Money >= amount )
        {
            RemoveMoney( amount );
            return true;
        }
        return false;
    }
}
