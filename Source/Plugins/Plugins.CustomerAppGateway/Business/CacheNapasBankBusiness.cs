using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheNapasBankBusiness
    {
    }
    public class CacheNapasBankBusiness<T> : CacheMemoryBusiness<T> where T : NapasBankData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (NapasBankData item in GeneralBusiness.LoadNapasBanks())
            {
                cacheDictionary.TryAdd(item.BankCode, item);
            }
        }
    }
}
