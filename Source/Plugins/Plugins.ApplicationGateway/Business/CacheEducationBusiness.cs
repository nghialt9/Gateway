using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheEducationBusiness<T> : CacheMemoryBusiness<T> where T : MasterEducationData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterEducationData item in GeneralBusiness.LoadEducation())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}
