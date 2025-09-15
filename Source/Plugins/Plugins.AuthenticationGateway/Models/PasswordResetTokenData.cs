using ServiceGateway.Core.DataTransfer;

namespace Plugins.AuthenticationGateway.DataTransfer
{
    public class PasswordResetTokenData : CacheData
    {
        public string UserName  { get; set; }
        public string DisplayName { get; set; }
        public string TokenCode { get; set; }
        public string ExpireCode { get; set; }
    }
}