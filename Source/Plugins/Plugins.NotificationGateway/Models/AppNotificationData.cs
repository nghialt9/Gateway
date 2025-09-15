using ServiceGateway.Library.Extension;

namespace Plugins.NotificationGateway.Models
{
    public class AppNotificationData
    {
        public string To { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Image { get; set; }
        public bool IsTopic { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}