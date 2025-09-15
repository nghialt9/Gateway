using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.PaymentGateway.Business
{
    public class CacheAPIGWConfigBusiness<T> : CacheRedisBusiness<T> where T : APIGWConfigData
    {
        public CacheAPIGWConfigBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 20;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}
