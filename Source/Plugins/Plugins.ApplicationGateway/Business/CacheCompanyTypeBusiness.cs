using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Business
{
    public class CacheCompanyTypeBusiness<T> : CacheMemoryBusiness<T> where T : MasterCompanyTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (MasterCompanyTypeData item in GeneralBusiness.LoadCompanyType())
            {
                cacheDictionary.TryAdd(item.Display, item);
            }
        }
    }
}
