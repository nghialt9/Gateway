using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheVNPayCodeBusiness<T> : CacheMemoryBusiness<T> where T : VNPayCodeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (VNPayCodeData item in GeneralBusiness.LoadVNPayCodes())
            {
                cacheDictionary.TryAdd(item.Code, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadVNPayCode(key);
        }
    }
}