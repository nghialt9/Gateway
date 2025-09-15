using ServiceGateway.Library.Extension;

namespace Plugins.ESBGateway.Models
{
    public class NotificationData
    {
        public string To { get; set; }
        public string Token { get; set; }
        public bool IsSMS { get; set; }
        public string PhoneNumber { get; set; }
        public string MessageType { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        public string NotificationType { get; set; }
        public string DeviceID { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; }
    }
}