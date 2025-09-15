using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class SavisTokenResponseData
    {
        [DataMember(Name = "access_token")] 
        public string AccessToken { get; set; }

        [DataMember(Name = "scope")] 
        public string Scope { get; set; }

        [DataMember(Name = "token_type")] 
        public string TokenType { get; set; }

        [DataMember(Name = "expires_in")] 
        public int ExpiresIn { get; set; }
    }
}