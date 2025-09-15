using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class SavisBaseResponseData
    {
        [DataMember(Name = "code")]
        public int Code { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "traceId")]
        public string TraceId { get; set; }

        public string ResponseCode => Code.ToString();
    }
}