using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheDesignationBusiness<T> : CacheMemoryBusiness<T> where T : DesignationData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (DesignationData item in GeneralBusiness.LoadDesignations())
            {
                cacheDictionary.TryAdd(item.DesignationCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadDesignation(key);
        }
    }
}