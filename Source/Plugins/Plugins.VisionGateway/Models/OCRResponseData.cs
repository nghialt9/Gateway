using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class OCRResponseData
    {
        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "data")]
        public OCRData Data { get; set; }
    }
}