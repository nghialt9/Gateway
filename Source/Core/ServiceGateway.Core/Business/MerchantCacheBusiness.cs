using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Business
{
    public class MerchantCacheBusiness<T> : CacheRedisBusiness<T> where T : MerchantData
    {
        public MerchantCacheBusiness()
        {
            IsAutoSync = true;
            IsSupportMultiKeys = false;
            Timeout = 0;
            IsTimeoutExtend = false;
            DatabaseIndex = 0;
            IsReloadOnStart = true;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MerchantData item in MerchantBusiness.QueryListMerchants())
            {
                cacheDictionary.TryAdd(item.MerchantID, item);
            }
        }

        protected override CacheData Load(string merchantID)
        {
            MerchantData merchantInfo = MerchantBusiness.QueryMerchant(merchantID);
            return merchantInfo;
        }
    }
}