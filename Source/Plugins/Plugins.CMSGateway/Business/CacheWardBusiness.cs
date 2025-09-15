using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CMSGateway.Business
{
    public class CacheWardBusiness<T> : CacheMemoryBusiness<T> where T : CMSWardData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (CMSWardData item in GeneralBusiness.LoadWards())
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