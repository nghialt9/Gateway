using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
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
