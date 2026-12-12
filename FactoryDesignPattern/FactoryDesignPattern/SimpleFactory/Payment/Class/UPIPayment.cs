using FactoryDesignPattern.SimpleFactory.Payment.Interface;

namespace FactoryDesignPattern.SimpleFactory.Payment.Class;

public class UPIPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"UPI Payment : {amount}");
    }
}
