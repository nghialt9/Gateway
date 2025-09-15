using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models
{
    [DataContract]
    public class ApnPayloadData
    {
        [DataMember(Name = "headers")]
        public ApnHeaderData Headers { get; set; } = new ApnHeaderData();
    }

    [DataContract]
    public class ApnHeaderData
    {
        [DataMember(Name = "apns-push-type")]
        public string PushType { get; set; } = "alert";

        [DataMember(Name = "apns-priority")]
        public int Priority { get; set; } = 10;

        [DataMember(Name = "apns-topic")]
        public string Topic { get; set; } = "com.vietcredit";
    }
}