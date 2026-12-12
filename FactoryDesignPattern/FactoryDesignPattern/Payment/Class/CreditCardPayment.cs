using FactoryDesignPattern.Payment.Interface;

namespace FactoryDesignPattern.Payment.Class;

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Credit Card Payment : {amount}");
    }
}
