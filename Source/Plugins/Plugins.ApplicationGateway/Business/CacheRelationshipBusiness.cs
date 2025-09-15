using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheRelationshipBusiness<T> : CacheMemoryBusiness<T> where T : RelationshipData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (RelationshipData item in GeneralBusiness.LoadRelationships())
            {
                cacheDictionary.TryAdd(item.RelationshipCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadRelationship(key);
        }
    }
}