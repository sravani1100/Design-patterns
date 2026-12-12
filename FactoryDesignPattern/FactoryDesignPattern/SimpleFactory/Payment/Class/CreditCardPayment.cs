using FactoryDesignPattern.SimpleFactory.Payment.Interface;

namespace FactoryDesignPattern.SimpleFactory.Payment.Class;

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Credit Card Payment : {amount}");
    }
}
