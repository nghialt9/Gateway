using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class SavisResponseData<T> : SavisBaseResponseData
    {
        [DataMember(Name = "data")] 
        public T Data { get; set; }
    }
}