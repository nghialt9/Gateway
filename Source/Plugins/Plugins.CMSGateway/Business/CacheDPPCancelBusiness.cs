using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CMSGateway.Business
{
    public class CacheDPPCancelBusiness<T> : CacheRedisBusiness<T> where T : PaymentPlanRefund
    {
        public CacheDPPCancelBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 30;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}