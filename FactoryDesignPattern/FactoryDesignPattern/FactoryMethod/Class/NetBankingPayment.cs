using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Class;

public class NetBankingPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Net Banking Payment : {amount}");
    }
}

