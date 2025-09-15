using ServiceGateway.Library.Extension;

namespace Plugins.ScheduleGateway.Models
{
    public class NotificationPushData
    {
        public string To { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}
