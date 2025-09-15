using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models.DOPCard
{
    [DataContract]
    public class DOPCardGetTokenRequest
    {
        [DataMember(Name = "username")]
        public string UserName { get; set; }

        [DataMember(Name = "password")]
        public string Password { get; set; }

        [DataMember(Name = "service")]
        public string ServiceName { get; set; }

        [DataMember(Name = "hash")]
        public string Hash { get; set; }
    }
}