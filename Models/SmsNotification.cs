namespace NotificationApp.Models
{
    // Child class — inherits from Notification, adds SMS-specific detail
    internal class SmsNotification : Notification
    {
        public string ToPhone { get; set; } = string.Empty;

        public SmsNotification(string message, string toPhone) : base(message)
        {
            ToPhone = toPhone;
        }

        public override string ToString()
        {
            return $"[SMS NOTIFICATION]\nTo     : {ToPhone}\n{base.ToString()}";
        }
    }
}