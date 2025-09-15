using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheWardBusiness<T> : CacheMemoryBusiness<T> where T : WardData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (WardData item in GeneralBusiness.LoadWards())
            {
                cacheDictionary.TryAdd(item.WardCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadWard(key);
        }
    }
}