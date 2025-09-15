using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheMaritalStatusBusiness<T> : CacheMemoryBusiness<T> where T : MasterMaritalStatusData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterMaritalStatusData item in GeneralBusiness.LoadMaritalStatuses())
            {
                cacheDictionary.TryAdd(item.MaritalStatusCode, item);
            }
        }
    }
}