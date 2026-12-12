
using FactoryDesignPattern.SimpleFactory.Notification.Classes;
using FactoryDesignPattern.SimpleFactory.Notification.Interfaces;

namespace FactoryDesignPattern.SimpleFactory.Notification.Factory;

public class NotificationFactory
{
    public INotification CreateNotification(string type)
    {
        switch (type.ToLower())
        {
            case "email":
                return new EmailNotification();
            case "sms":
                return new SmsNotification();
            case "whatsapp":
                return new WhatsAppNotification();
            default:
                throw new ArgumentException("Invalid notification type.");
        }
    }
}

