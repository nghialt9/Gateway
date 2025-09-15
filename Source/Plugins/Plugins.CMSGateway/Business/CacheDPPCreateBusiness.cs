using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheDPPCreateBusiness<T> : CacheRedisBusiness<T> where T : PaymentPlanCreate
    {
        public CacheDPPCreateBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 28;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}