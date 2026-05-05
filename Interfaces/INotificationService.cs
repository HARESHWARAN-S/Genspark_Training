using NotificationApp.Models;

namespace NotificationApp.Interfaces
{
    // Interface — defines the contract any notification service must follow
    // Future channels (WhatsApp, Push) just implement this interface
    internal interface INotificationService
    {
        void AddUser(User user);
        void SendEmailNotification(string userName, string message);
        void SendSmsNotification(string userName, string message);
        void ListUsers();
    }
}