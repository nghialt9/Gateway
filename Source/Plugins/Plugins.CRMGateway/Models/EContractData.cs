using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class EContractData
    {
        [DataMember]
        public string CIFNumber { get; set; }

        [DataMember]
        public string IdentityNumber { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string ApplicationNumber { get; set; }

        [DataMember]
        public string DocumentStatus { get; set; }

        [DataMember]
        public string DocumentStatusDescription { get; set; }

        [DataMember(Name = "State")]
        public string State { get; set; }

        [DataMember]
        public string StateCode => State;

        [DataMember]
        public string StateName { get; set; }

        [DataMember]
        public string FileUrl { get; set; }

        [DataMember]
        public string EContractFilePreview { get; set; }
    }
}