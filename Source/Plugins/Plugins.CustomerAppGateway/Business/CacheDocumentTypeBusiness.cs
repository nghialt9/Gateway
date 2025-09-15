using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheDocumentTypeBusiness<T> : CacheMemoryBusiness<T> where T : MasterDocumentTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterDocumentTypeData item in GeneralBusiness.LoadDocumentTypes())
            {
                cacheDictionary.TryAdd(item.DocumentTypeCode, item);
            }
        }
    }
}