using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class KYCVerifyResponseData
    {
        [DataMember(Name = "status")]
        public string Result { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "opid")]
        public string OpID { get; set; }

        [DataMember(Name = "matching_distance")]
        public string MatchingDistance { get; set; }

        [DataMember(Name = "conf_score")]
        public string ConfidentScore { get; set; }
    }
}