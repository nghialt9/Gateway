using Plugins.ESBGateway.Models;

using ServiceGateway.Core.Business;

namespace Plugins.ESBGateway.Business
{
    public class DeviceCacheBusiness<T>
        : CacheRedisReadOnlyBusiness<T>
        where T : DeviceReadOnlyCacheData
    {
        public DeviceCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 0;
            IsTimeoutExtend = false;
            DatabaseIndex = 10;
        }
    }
}