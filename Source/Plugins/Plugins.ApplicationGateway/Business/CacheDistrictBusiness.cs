using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheDistrictBusiness<T> : CacheMemoryBusiness<T> where T : DistrictData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (DistrictData item in GeneralBusiness.LoadDistricts())
            {
                cacheDictionary.TryAdd(item.DistrictCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadDistrict(key);
        }
    }
}