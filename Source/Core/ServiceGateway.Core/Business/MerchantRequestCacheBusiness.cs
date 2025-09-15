using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Business
{
    public class MerchantRequestCacheBusiness<T> : CacheMemoryBusiness<T> where T : MerchantRequestData
    {
        public MerchantRequestCacheBusiness()
        {
            IsAutoSync = true;
            IsSupportMultiKeys = false;
            Timeout = UnitEnum.Day / UnitEnum.Minute;
            IsTimeoutExtend = false;
            //DatabaseIndex = 0;
            //IsReloadOnStart = true;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MerchantRequestData item in MerchantBusiness.LoadCacheRequest(null))
            {
                cacheDictionary.TryAdd(item.RequestID, item);
            }
        }
    }
}