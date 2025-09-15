using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwBVBInquiryEscrowAccountData
    {
        [DataMember]
        public decimal Balance { get; set; }

        [DataMember]
        public string ResponseTime { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string RefRequestID { get; set; }
    }
}
