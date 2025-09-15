using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheRelationshipBusiness<T> : CacheMemoryBusiness<T> where T : MasterRelationshipData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterRelationshipData item in GeneralBusiness.LoadRelationships())
            {
                cacheDictionary.TryAdd(item.RelationshipCode, item);
            }
        }
    }
}