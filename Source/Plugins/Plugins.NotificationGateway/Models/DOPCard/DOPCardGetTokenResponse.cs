using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models.DOPCard
{
    public class DOPCardGetTokenResponse
    {
        [DataMember(Name = "success")]
        public bool IsSuccess { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "data")]
        public DOPCardGetTokenData Data { get; set; }
    }
    [DataContract]
    public class DOPCardGetTokenData
    {
        [DataMember(Name = "access_token")]
        public string Token { get; set; }

        [DataMember(Name = "expires_in")]
        public int ExpiresIn { get; set; }

        [DataMember(Name = "token_type")]
        public string TokenType { get; set; }
    }
}