using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public abstract class EContractBaseResponseData
    {
        [DataMember] 
        public int? NextStep { get; set; }

        [DataMember] 
        public int? Step { get; set; }
    }
}