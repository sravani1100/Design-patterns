using FactoryDesignPattern.Notification.Interfaces;

namespace FactoryDesignPattern.Notification.Classes;

public class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}

