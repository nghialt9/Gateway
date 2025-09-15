using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheMaritalStatusBusiness<T> : CacheMemoryBusiness<T> where T : MasterMaritalData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterMaritalData item in GeneralBusiness.LoadMaritalStatus())
            {
                cacheDictionary.TryAdd(item.MaritalStatusCode, item);
            }
        }
    }
}
