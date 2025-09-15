using Plugins.OTPGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.OTPGateway.Business
{
    public class OTPSessionCacheBusiness<T> : CacheRedisBusiness<T> where T : OTPSessionData
    {
        public OTPSessionCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 30;     // 30 minutes
            IsTimeoutExtend = false;
            DatabaseIndex = 4;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}