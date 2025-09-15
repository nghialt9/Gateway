using Plugins.OTPGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.OTPGateway.Business
{
    public class OTPCacheBusiness<T> : CacheRedisBusiness<T> where T : OTPData
    {
        public OTPCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = OTPBusiness.GetOTPTimeout();
            IsTimeoutExtend = false;
            DatabaseIndex = 2;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}