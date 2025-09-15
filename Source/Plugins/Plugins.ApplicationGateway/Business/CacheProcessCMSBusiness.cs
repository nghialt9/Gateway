using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheProcessCMSBusiness<T> : CacheRedisBusiness<T> where T : ProcessData
    {
        public CacheProcessCMSBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 12;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}