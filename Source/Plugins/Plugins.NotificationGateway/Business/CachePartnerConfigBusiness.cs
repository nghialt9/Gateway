using Plugins.NotificationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.NotificationGateway.Business
{
    public class CachePartnerConfigBusiness<T> : CacheRedisBusiness<T> where T : PartnerConfigData
    {
        public CachePartnerConfigBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 14;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}
