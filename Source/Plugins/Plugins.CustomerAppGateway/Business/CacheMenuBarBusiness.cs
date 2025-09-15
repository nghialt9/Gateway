using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheMenuBarBusiness<T> : CacheMemoryBusiness<T> where T : MenuBarData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MenuBarData item in GeneralBusiness.LoadMenuBars())
            {
                cacheDictionary.TryAdd(item.MenuBarID.ToString(), item);
            }
        }
    }
}