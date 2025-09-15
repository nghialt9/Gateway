using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CMSGateway.Business
{
    public class CacheCityBusiness<T> : CacheMemoryBusiness<T> where T : CMSCityData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (CMSCityData item in GeneralBusiness.LoadCities())
            {
                cacheDictionary.TryAdd(item.CityCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadCity(key);
        }
    }
}