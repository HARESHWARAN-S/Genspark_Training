using NotificationApp.Interfaces;
using NotificationApp.Models;
using NotificationApp.Services;

namespace NotificationApp
{
    internal class Program
    {
        // Declared as interface type — same pattern as ICustomerInteract in banking app
        // Any class implementing INotificationService can be swapped in here
        INotificationService notificationService;

        public Program()
        {
            notificationService = new NotificationService();
        }

        void Run()
        {
            int choice;
            do
            {
                Console.WriteLine("\n============================");
                Console.WriteLine("   ABC Company Notifier");
                Console.WriteLine("============================");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. Send Email Notification");
                Console.WriteLine("3. Send SMS Notification");
                Console.WriteLine("4. List All Users");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                int.TryParse(Console.ReadLine(), out choice);

                if (choice == 1)
                {
                    User user = TakeUserDetails();
                    notificationService.AddUser(user);
                }
                else if (choice == 2)
                {
                    Console.Write("Enter the user's name to notify: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Enter the message: ");
                    string message = Console.ReadLine() ?? "";
                    notificationService.SendEmailNotification(name, message);
                }
                else if (choice == 3)
                {
                    Console.Write("Enter the user's name to notify: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Enter the message: ");
                    string message = Console.ReadLine() ?? "";
                    notificationService.SendSmsNotification(name, message);
                }
                else if (choice == 4)
                {
                    notificationService.ListUsers();
                }

            } while (choice != 5);

            Console.WriteLine("Goodbye!");
        }

        private User TakeUserDetails()
        {
            Console.Write("Enter user's full name   : ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter user's email       : ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter user's phone number: ");
            string phone = Console.ReadLine() ?? "";

            return new User(name, email, phone);
        }

        static void Main(string[] args)
        {
            new Program().Run();
        }
    }
}