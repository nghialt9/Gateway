using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheIncomeTypeBusiness<T> : CacheMemoryBusiness<T> where T : MasterIncomeTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterIncomeTypeData item in GeneralBusiness.LoadIncomeType())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}
