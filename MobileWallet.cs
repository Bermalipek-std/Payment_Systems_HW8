using System;

public class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount} TL using a mobile wallet.");
    }
}