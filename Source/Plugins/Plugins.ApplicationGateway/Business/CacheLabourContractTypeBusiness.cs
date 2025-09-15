using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheLabourContractTypeBusiness<T> : CacheMemoryBusiness<T> where T : MasterLabourContractTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterLabourContractTypeData item in GeneralBusiness.LoadLabourContractType())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}
