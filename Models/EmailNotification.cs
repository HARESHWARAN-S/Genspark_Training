namespace NotificationApp.Models
{
    // Child class — inherits from Notification, adds email-specific detail
    internal class EmailNotification : Notification
    {
        public string ToEmail { get; set; } = string.Empty;

        public EmailNotification(string message, string toEmail) : base(message)
        {
            ToEmail = toEmail;
        }

        public override string ToString()
        {
            return $"[EMAIL NOTIFICATION]\nTo     : {ToEmail}\n{base.ToString()}";
        }
    }
}