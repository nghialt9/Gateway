using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    public abstract class SavisBaseRequestData
    {
        [IgnoreDataMember] 
        public string RequestID { get; set; }
    }
}