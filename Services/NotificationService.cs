using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Services
{
    internal class NotificationService : INotificationService
    {
        // In-memory store — mirrors the List<Account> pattern from banking app
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            Console.WriteLine($"\nUser '{user.Name}' added successfully.");
        }

        public void SendEmailNotification(string userName, string message)
        {
            // Polymorphism: we work through the Notification base type,
            // but the actual object is an EmailNotification
            User? user = FindUserByName(userName);
            if (user == null) return;

            Notification notification = new EmailNotification(message, user.Email);
            Deliver(notification);
        }

        public void SendSmsNotification(string userName, string message)
        {
            User? user = FindUserByName(userName);
            if (user == null) return;

            Notification notification = new SmsNotification(message, user.Phone);
            Deliver(notification);
        }

        public void ListUsers()
        {
            if (users.Count == 0)
            {
                Console.WriteLine("No users registered yet.");
                return;
            }
            Console.WriteLine("\n--- Registered Users ---");
            foreach (var user in users)
                Console.WriteLine(user);
            Console.WriteLine("------------------------");
        }

        // Private helpers — mirrors TakeCustomerDetails / PrintAccount pattern
        private User? FindUserByName(string userName)
        {
            User? user = users.FirstOrDefault(
                u => u.Name.Equals(userName, StringComparison.OrdinalIgnoreCase)
            );

            if (user == null)
                Console.WriteLine($"No user found with the name '{userName}'.");

            return user;
        }

        private void Deliver(Notification notification)
        {
            Console.WriteLine("\n--- Notification Sent ---");
            Console.WriteLine(notification);
            Console.WriteLine("-------------------------");
        }
    }
}