using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CachePartnerPaymentBusiness<T> : CacheMemoryBusiness<T> where T : PartnerPaymentData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (PartnerPaymentData item in GeneralBusiness.LoadPartnerPayment())
            {
                cacheDictionary.TryAdd(item.PartnerCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadPartnerPayment(key);
        }
    }
}