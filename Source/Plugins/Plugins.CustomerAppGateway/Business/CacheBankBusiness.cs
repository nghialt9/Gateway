using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheBankBusiness<T> : CacheMemoryBusiness<T> where T : BankData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (BankData item in GeneralBusiness.LoadBanks())
            {
                cacheDictionary.TryAdd(item.BankCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadBank(key);
        }
    }
}