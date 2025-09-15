using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheNapas247MembersBusiness<T> : CacheMemoryBusiness<T> where T : Napas247MemberData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (Napas247MemberData item in GeneralBusiness.LoadNapas247Members())
            {
                cacheDictionary.TryAdd(FunctionBase.ToString(item.BenId), item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadCardType(key);
        }
    }
}