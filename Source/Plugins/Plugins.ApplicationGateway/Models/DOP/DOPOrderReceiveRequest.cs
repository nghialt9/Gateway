using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Services
{
    [DataContract]
    public class DOPOrderReceiveRequest
    {
        [DataMember(Name = "order_code")]
        public string OrderCode { get; set; }
        [DataMember(Name = "phone_number")]
        public string PhoneNumber { get; set; }
        [DataMember]
        public string RequestDateTime { get; set; }
        [DataMember]
        public string RequestId { get; set; }
    }
}