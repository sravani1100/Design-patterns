using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Class;

public class UPIPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"UPI Payment : {amount}");
    }
}
