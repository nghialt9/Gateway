using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.PaymentGateway.Business
{
    public class CacheCMSPaymentBusiness<T> : CacheRedisBusiness<T> where T : CMSPaymentData
    {
        public CacheCMSPaymentBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 24;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}
