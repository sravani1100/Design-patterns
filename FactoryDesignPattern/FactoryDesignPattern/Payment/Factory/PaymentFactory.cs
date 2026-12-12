using FactoryDesignPattern.Payment.Class;
using FactoryDesignPattern.Payment.Interface;

namespace FactoryDesignPattern.Payment.Factory;

public class PaymentFactory
{
    public IPayment CreatePayment(string type)
    {
        switch (type.ToLower()){
            case "1":
                return new UPIPayment();
            case "2":
                return new NetBankingPayment();
            case "3":
                return new CreditCardPayment();
            default:
                throw new ArgumentException("Invalid payment type.");
        }
    }
}
