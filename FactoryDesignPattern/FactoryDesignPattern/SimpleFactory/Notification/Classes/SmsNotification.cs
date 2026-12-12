using FactoryDesignPattern.SimpleFactory.Notification.Interfaces;

namespace FactoryDesignPattern.SimpleFactory.Notification.Classes;

public class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Sms sent: {message}");
    }
}

