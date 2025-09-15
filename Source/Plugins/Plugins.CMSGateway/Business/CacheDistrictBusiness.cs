using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CMSGateway.Business
{
    public class CacheDistrictBusiness<T> : CacheMemoryBusiness<T> where T : CMSDistrictData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (CMSDistrictData item in GeneralBusiness.LoadDistricts())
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