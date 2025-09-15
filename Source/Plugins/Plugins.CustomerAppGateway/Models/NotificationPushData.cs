using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationPushData
    {
        public string To { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Image { get; set; }
        public bool IsTopic { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}