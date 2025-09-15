using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheDesignationBusiness<T> : CacheMemoryBusiness<T> where T : MasterDesignationData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterDesignationData item in GeneralBusiness.LoadDesignations())
            {
                cacheDictionary.TryAdd(item.DesignationCode, item);
            }
        }
    }
}