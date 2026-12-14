//using FactoryDesignPattern.Notification.Factory;
//using FactoryDesignPattern.Notification.Interfaces;
//using FactoryDesignPattern.SimpleFactory.Payment.Factory;
//using FactoryDesignPattern.SimpleFactory.Payment.Interface;

//simple factory

//NotificationFactory notificationFactory = new NotificationFactory();

//INotification notification = notificationFactory.CreateNotification("sms");
//notification.Send("Hello Sravani.");

//Console.WriteLine("Select Option From Below: ");
//Console.WriteLine("1.UPI Payment");
//Console.WriteLine("2.Net Banking");
//Console.WriteLine("3.Credit Card Payment.");

//string? choice = Console.ReadLine();

//PaymentFactory paymentFactory = new PaymentFactory();

//IPayment payment = paymentFactory.CreatePayment(choice);
//payment.Pay(200);





//Factory Method
//using FactoryDesignPattern.FactoryMethod.Factory.Abstract;
//using FactoryDesignPattern.FactoryMethod.Factory.Class;
//using FactoryDesignPattern.FactoryMethod.Interface;

//PaymentCreator paymentCreator = new UPIPaymentCreator();
//IPayment payment = paymentCreator.CreatePayment();
//payment.Pay(300);

//Template method
//PaymentCreator paymentCreator = new CreditCardPaymentCreator();
//paymentCreator.ProcessPayment(500);


//Abstract Factory
using FactoryDesignPattern.AbstractFactory.Factory;
using FactoryDesignPattern.AbstractFactory.Interface;

IDatabaseFactory factory = new SqlDatabaseFactory();
IDbConnection connection = factory.CreateConnection();
IDbCommand command = factory.CreateCommand();

connection.Connect();
command.Execute();

