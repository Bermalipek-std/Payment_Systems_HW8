using System;

public class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount} TL by credit card.");
    }
}