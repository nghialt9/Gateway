using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheHouseTypeBusiness<T> : CacheMemoryBusiness<T> where T : MasterHouseTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterHouseTypeData item in GeneralBusiness.LoadHouseType())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}
