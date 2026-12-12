using FactoryDesignPattern.Notification.Interfaces;

namespace FactoryDesignPattern.Notification.Classes;

public class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Sms sent: {message}");
    }
}

