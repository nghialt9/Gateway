using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models.OpesData
{
    public class OpesTokenData : OpesBaseResponse
    {
        public OpesContentData Content { get; set; }
    }

    [DataContract]
    public class OpesContentData
    {
        [DataMember(Name = "token")]
        public string Token { get; set; }
        [DataMember(Name = "ttl")]
        public int ExpiredSecond { get; set; }
    }
}