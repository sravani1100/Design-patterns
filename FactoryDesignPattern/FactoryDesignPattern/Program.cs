using FactoryDesignPattern.Notification.Factory;
using FactoryDesignPattern.Notification.Interfaces;
using FactoryDesignPattern.Payment.Factory;
using FactoryDesignPattern.Payment.Interface;

//NotificationFactory notificationFactory = new NotificationFactory();

//INotification notification = notificationFactory.CreateNotification("sms");
//notification.Send("Hello Sravani.");

Console.WriteLine("Select Option From Below: ");
Console.WriteLine("1.UPI Payment");
Console.WriteLine("2.Net Banking");
Console.WriteLine("3.Credit Card Payment.");

string? choice = Console.ReadLine();

PaymentFactory paymentFactory = new PaymentFactory();

IPayment payment = paymentFactory.CreatePayment(choice);
payment.Pay(200);

