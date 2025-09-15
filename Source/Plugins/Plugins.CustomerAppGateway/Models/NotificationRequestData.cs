using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationRequestData
    {
        public string RequestID { get; set; }
        public string CIFNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string DeviceID { get; set; }
        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string ShortDescription { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; }
    }
}