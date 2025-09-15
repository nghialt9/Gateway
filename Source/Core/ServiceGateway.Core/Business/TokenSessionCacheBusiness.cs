using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Business
{
    public class TokenSessionCacheBusiness<T> : CacheRedisBusiness<T> where T : TokenSessionData
    {
        public TokenSessionCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 15;
            IsTimeoutExtend = true;
            DatabaseIndex = 8;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}