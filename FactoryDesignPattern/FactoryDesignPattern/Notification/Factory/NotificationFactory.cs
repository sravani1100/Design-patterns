using FactoryDesignPattern.Notification.Classes;
using FactoryDesignPattern.Notification.Interfaces;

namespace FactoryDesignPattern.Notification.Factory;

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

