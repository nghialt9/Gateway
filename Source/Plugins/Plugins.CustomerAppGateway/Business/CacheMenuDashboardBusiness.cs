using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheMenuDashboardBusiness<T> : CacheMemoryBusiness<T> where T : MenuDashboardData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MenuDashboardData item in GeneralBusiness.LoadMenuDashboards())
            {
                cacheDictionary.TryAdd(item.MenuDashboardID.ToString(), item);
            }
        }
    }
}