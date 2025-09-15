using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class SavisEContractSignConfirmRequestData : SavisBaseRequestData
    {
        [DataMember(Name = "requestId")] 
        public string PartnerRequestId { get; set; }

        [DataMember] 
        public string SadRequestId { get; set; }

        [DataMember] 
        public string UserId { get; set; }

        [DataMember] 
        public string DeviceId { get; set; }

        [DataMember] 
        public string OuId { get; set; }

        [DataMember] 
        public string IdentityNo { get; set; }

        [DataMember] 
        public string Email { get; set; }

        [DataMember] 
        public string Phone { get; set; }

        [DataMember] 
        public string OTP { get; set; }

        [DataMember] 
        public string JWT { get; set; }

        [DataMember] 
        public string Organization { get; set; } = "VietCredit";

        [DataMember] 
        public string OrganizationUnit { get; set; }

        [DataMember] 
        public string Username { get; set; }
    }
}