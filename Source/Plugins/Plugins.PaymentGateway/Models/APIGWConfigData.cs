using System;
using ServiceGateway.Core.Models;

namespace Plugins.PaymentGateway.Models
{
    public class APIGWConfigData : CacheData
    {
        public string ServiceUrl { get; set; }
        public string AccessToken { get; set; }
        public string ServiceCode { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string SecretKey { get; set; }
        public string IvKey { get; set; }
        public bool IsDisable { get; set; }
        public string PilotAccounts { get; set; }
        public DateTime ExpireAt { get; set; }
    }
}