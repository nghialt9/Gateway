using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models
{
    [DataContract]
    public class LegacyPushNotificationData
    {
        [DataMember(Name = "title")]
        public string Title { get; set; }

        [DataMember(Name = "body")]
        public string Body { get; set; }

        [DataMember(Name = "badge")]
        public int Badge { get; set; } = 1;

        [DataMember(Name = "click_action")]
        public string ClickAction { get; set; } = "FLUTTER_NOTIFICATION_CLICK";
    }
}