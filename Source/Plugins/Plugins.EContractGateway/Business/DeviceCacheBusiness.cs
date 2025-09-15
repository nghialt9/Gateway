using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.EContractGateway.Business
{
    public class DeviceCacheBusiness<T> : CacheRedisBusiness<T> where T : DeviceCacheData
    {
        public DeviceCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 60;
            IsTimeoutExtend = true;
            DatabaseIndex = 10;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}