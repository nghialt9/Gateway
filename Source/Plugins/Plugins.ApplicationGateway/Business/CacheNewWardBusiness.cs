using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheNewWardBusiness<T> : CacheMemoryBusiness<T> where T : NewWardData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (NewWardData item in GeneralBusiness.LoadNewWard())
            {
                cacheDictionary.TryAdd(item.WardCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadNewWard(key);
        }
    }
}