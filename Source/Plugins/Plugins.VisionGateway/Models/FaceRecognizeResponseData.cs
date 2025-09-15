using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class FaceRecognizeResponseData
    {
        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "match")]
        public string Match { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "data")]
        public FaceMatchData Data { get; set; }

        [DataMember(Name = "opid")]
        public string OpID { get; set; }

        [DataMember(Name = "warning")]
        public string Warning { get; set; }
    }
}