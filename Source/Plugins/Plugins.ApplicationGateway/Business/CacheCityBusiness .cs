using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheCityBusiness<T> : CacheMemoryBusiness<T> where T : CityData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (CityData item in GeneralBusiness.LoadCities())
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