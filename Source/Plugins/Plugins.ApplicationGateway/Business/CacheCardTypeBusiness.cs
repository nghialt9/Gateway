using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheCardTypeBusiness<T> : CacheMemoryBusiness<T> where T : CardTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (CardTypeData item in GeneralBusiness.LoadCardTypes())
            {
                cacheDictionary.TryAdd(item.CardTypeCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadCardType(key);
        }
    }
}