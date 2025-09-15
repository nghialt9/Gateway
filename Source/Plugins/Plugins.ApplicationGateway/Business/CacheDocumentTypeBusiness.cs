using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheDocumentTypeBusiness<T> : CacheMemoryBusiness<T> where T : DocumentTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (DocumentTypeData item in GeneralBusiness.LoadDocumentTypes())
            {
                cacheDictionary.TryAdd(item.DocumentTypeCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadDocumentType(key);
        }
    }
}