using FactoryDesignPattern.SimpleFactory.Payment.Interface;

namespace FactoryDesignPattern.SimpleFactory.Payment.Class;

public class NetBankingPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Net Banking Payment : {amount}");
    }
}

