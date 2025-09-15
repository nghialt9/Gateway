using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwDisbursementCompletionData
    {
        [DataMember]
        public int Status { get; set; }

        [DataMember]
        public string RefNum { get; set; }

        [DataMember]
        public string ErrorCode { get; set; }

        [DataMember]
        public string AuthId { get; set; }

        [DataMember]
        public string ErrorDesc { get; set; }
    }
}
