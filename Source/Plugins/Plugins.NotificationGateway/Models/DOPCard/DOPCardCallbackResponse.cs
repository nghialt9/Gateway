using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models.DOPCard
{
    [DataContract]
    public class DOPCardCallbackResponse
    {
        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "data")]
        public string Data { get; set; }

        [DataMember(Name = "code")]
        public int Code { get; set; }
    }
}