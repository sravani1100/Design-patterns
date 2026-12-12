using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Class;

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Credit Card Payment : {amount}");
    }
}
