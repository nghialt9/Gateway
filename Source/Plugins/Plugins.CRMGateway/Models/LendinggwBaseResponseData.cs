using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwBaseResponseData<T> where T : class
    {
        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public T Data { get; set; }

        [DataMember]
        public string ResponseId { get; set; }

        [DataMember]
        public string ResponseTime { get; set; }

        [DataMember]
        public virtual bool Success { get; set; }

        [IgnoreDataMember]
        public virtual bool IsTimeOut { get; set; }
    }
}
