using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwQueryStatusData
    {
        [DataMember]
        public string RefRequestID { get; set; }
    }
}
