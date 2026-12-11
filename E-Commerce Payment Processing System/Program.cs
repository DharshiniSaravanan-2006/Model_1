
using System;
using System.Collections.Generic;

abstract class PaymentProcessor
{
    protected double Amount { get; set; }

    public PaymentProcessor(double amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Payment of Rs.{Amount} completed.");
    }
}

class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(double amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card details verified.");
        Console.WriteLine("Card payment authorized successfully.");
    }
}

class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(double amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal login verified.");
        Console.WriteLine("PayPal payment completed successfully.");
    }
}

class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>()
        {
            new CreditCardProcessor(2500),
            new PayPalProcessor(1500)
        };

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();
            Console.WriteLine();
        }
    }
}
