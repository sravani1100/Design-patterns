using FactoryDesignPattern.Payment.Interface;

namespace FactoryDesignPattern.Payment.Class;

public class NetBankingPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Net Banking Payment : {amount}");
    }
}

