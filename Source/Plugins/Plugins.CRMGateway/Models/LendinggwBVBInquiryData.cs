using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwBVBInquiryData
    {
        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string RefRequestID { get; set; }
    }
}
