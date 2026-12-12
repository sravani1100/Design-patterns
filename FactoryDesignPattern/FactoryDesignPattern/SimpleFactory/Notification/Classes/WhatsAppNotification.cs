using FactoryDesignPattern.SimpleFactory.Notification.Interfaces;

namespace FactoryDesignPattern.SimpleFactory.Notification.Classes;

public class WhatsAppNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"WhatsApp sent: {message}");
    }
}

