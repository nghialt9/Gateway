using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class EContractSummaryData
    {
        [DataMember] public bool IsContractOnline { get; set; }
        [DataMember] public bool IsContractSigned { get; set; }
        [DataMember] public bool IsEFormSigned { get; set; }
        [DataMember] public string EContractCode { get; set; }
    }
}