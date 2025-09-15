using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ScheduleGateway.Business
{
    public class CacheNotiNewAppConfigBusiness<T> : CacheRedisBusiness<T> where T : NotiNewAppConfigData
    {
        public CacheNotiNewAppConfigBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 22;
            IsReloadOnStart = false;
        }


        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}
