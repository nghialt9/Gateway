using ServiceGateway.Library.Extension;

namespace Plugins.ESBGateway.Models
{
    public class NotificationRequestData
    {
        public string RequestID { get; set; }
        public string PhoneNumber { get; set; }
        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}