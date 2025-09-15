using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class SavisEContractRenewOTPRequestData : SavisBaseRequestData
    {
        [DataMember(Name = "requestId")] 
        public string PartnerRequestID { get; set; }
    }
}