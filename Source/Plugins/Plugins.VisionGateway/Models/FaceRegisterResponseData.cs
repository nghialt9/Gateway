using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class FaceRegisterResponseData
    {
        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "alias_id")]
        public string AliasID { get; set; }

        [DataMember(Name = "warning")]
        public string Warning { get; set; }
    }
}