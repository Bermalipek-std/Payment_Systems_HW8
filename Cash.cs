using System;

public class Cash : Payment
{
    public Cash(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount} TL in cash.");
    }
}