using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheUniversityBusiness<T> : CacheMemoryBusiness<T> where T : UniversitiesData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (UniversitiesData item in GeneralBusiness.LoadUniversities())
            {
                cacheDictionary.TryAdd(item.UniversityId.ToString(), item);
            }
        }
    }
}