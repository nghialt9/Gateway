using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class EFormResultData : EContractBaseResponseData
    {
        [DataMember] 
        public string EFormType { get; set; }

        [DataMember] 
        public string EFormCode { get; set; }

        [DataMember]
        public int EFormStatus { get; set; }

        [DataMember] 
        public string EFormFilePreview { get; set; }
        
        [DataMember]
        public string EFormImagePreview { get; set; }
    }
}