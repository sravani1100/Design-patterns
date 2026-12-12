using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Factory.Abstract;

public abstract class PaymentCreator
{
    //Factory Method
    public abstract IPayment CreatePayment();
}
