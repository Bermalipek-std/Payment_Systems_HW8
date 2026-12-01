using System;

public abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }
    public static decimal TotalPaid = 0m;

    protected Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment? other)
    {
        if (other is null)
            return 1;

        return Amount.CompareTo(other.Amount);
    }
}