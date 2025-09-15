using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheSourceIncomeBusiness<T> : CacheMemoryBusiness<T> where T : MasterSourceIncomeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterSourceIncomeData item in GeneralBusiness.LoadSourceIncome())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}