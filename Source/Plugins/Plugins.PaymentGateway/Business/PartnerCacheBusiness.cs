using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Security;

namespace Plugins.PaymentGateway.Business
{
    public class PartnerCacheBusiness<T> : CacheMemoryBusiness<T> where T : PartnerData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (PartnerData item in PartnerBusiness.GetPartners())
            {
                if (string.IsNullOrWhiteSpace(item.Password) == false)
                {
                    item.Password = CryptographyBase.DecryptSymmetric(Key.MasterKey, item.Password);
                }

                cacheDictionary.TryAdd(item.GetPrimaryKey(), item);
            }
        }
    }
}