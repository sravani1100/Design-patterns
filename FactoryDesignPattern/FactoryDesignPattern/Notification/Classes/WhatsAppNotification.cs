using FactoryDesignPattern.Notification.Interfaces;

namespace FactoryDesignPattern.Notification.Classes;

public class WhatsAppNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"WhatsApp sent: {message}");
    }
}

