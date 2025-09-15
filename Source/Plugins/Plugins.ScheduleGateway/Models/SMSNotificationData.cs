namespace Plugins.ScheduleGateway.Models
{
    public class SMSNotificationData
    {
        public string To { get; set; }
        public string Content { get; set; }
        public string AccountNumber { get; set; }
        public string FullName { get; set; }
        public string IsRead { get; set; }
        public string MessageType { get; set; }
        public bool? IsSMS { get; set; }
    }
}