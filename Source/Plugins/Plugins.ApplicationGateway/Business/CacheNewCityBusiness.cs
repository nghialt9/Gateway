using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheNewCityBusiness<T> : CacheMemoryBusiness<T> where T : Cities
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (Cities item in GeneralBusiness.LoadNewCities())
            {
                cacheDictionary.TryAdd(item.CityCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadNewCity(key);
        }
    }
}