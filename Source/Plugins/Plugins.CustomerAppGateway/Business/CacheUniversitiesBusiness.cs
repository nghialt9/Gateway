using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheUniversitiesBusiness<T> : CacheMemoryBusiness<T> where T : UniversityData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (UniversityData item in GeneralBusiness.LoadUniversities())
            {
                cacheDictionary.TryAdd(item.UniversityId.ToString(), item);
            }
        }
    }
}