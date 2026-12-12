using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Factory.Abstract;

public abstract class PaymentCreator
{
    //Factory Method
    public abstract IPayment CreatePayment();

    //Template Method
    public void ProcessPayment(decimal amount)
    {
        ValidatePayment(amount);
        IPayment payment = CreatePayment();
        payment.Pay(amount);
        LogPayment(amount);
    }

    private void ValidatePayment(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Invalid Payment amount.");
        }
        Console.WriteLine("Amount Validated Successfully.");
    }

    private void LogPayment(decimal amount)
    {
        Console.WriteLine($"Payment of {amount} processed.");
    }
}
