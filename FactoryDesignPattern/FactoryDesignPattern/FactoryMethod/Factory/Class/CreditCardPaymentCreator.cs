using FactoryDesignPattern.FactoryMethod.Class;
using FactoryDesignPattern.FactoryMethod.Factory.Abstract;
using FactoryDesignPattern.FactoryMethod.Interface;

namespace FactoryDesignPattern.FactoryMethod.Factory.Class;

public class CreditCardPaymentCreator : PaymentCreator
{
    public override IPayment CreatePayment()
    {
        return new CreditCardPayment();
    }
}
