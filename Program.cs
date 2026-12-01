using System;

Payment[] payments =
{
    new CreditCard(250m),
    new Cash(75m),
    new MobileWallet(150m)
};

Array.Sort(payments);

foreach (Payment payment in payments)
{
    payment.Pay();
}

Console.WriteLine($"Total paid: {Payment.TotalPaid} TL");