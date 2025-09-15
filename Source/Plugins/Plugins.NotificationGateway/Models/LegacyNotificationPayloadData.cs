using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models
{
    [DataContract]
    public class LegacyNotificationPayloadData
    {
        [DataMember(Name = "to")]
        public string To { get; set; }

        [DataMember(Name = "registration_ids")]
        public HashSet<string> RegistrationIDs { get; set; }

        [DataMember(Name = "priority")]
        public string Priority { get; set; } = "high";

        [DataMember(Name = "sound")]
        public string Sound { get; set; } = "default";

        [DataMember(Name = "content_available")]
        public bool ContentAvailable { get; set; } = true;

        [DataMember(Name = "notification")]
        public PushNotificationData Notification { get; set; } = new PushNotificationData();

        [DataMember(Name = "data")]
        public object Data { get; set; } = new object();

        [DataMember(Name = "apns")]
        public ApnPayloadData Apn { get; set; } = new ApnPayloadData();
    }
}