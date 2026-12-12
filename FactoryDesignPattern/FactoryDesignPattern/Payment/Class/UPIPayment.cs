using FactoryDesignPattern.Payment.Interface;

namespace FactoryDesignPattern.Payment.Class;

public class UPIPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"UPI Payment : {amount}");
    }
}
