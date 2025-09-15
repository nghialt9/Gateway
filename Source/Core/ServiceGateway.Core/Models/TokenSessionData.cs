using System.Collections.Concurrent;

using ServiceGateway.Core.Enum;

namespace ServiceGateway.Core.Models
{
    public class TokenSessionData : CacheData
    {
        public string OwnerID { get; set; }

        public object UserProfile { get; set; }

        public ConcurrentDictionary<AppTypeEnum, string> Tokens { get; set; }
            = new ConcurrentDictionary<AppTypeEnum, string>();
    }
}