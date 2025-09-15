using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Business
{
    public class TokenCacheBusiness<T> : CacheRedisBusiness<T> where T : TokenData
    {
        public TokenCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 15;
            IsTimeoutExtend = true;
            DatabaseIndex = 6;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}