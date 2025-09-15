using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheProductTypeBusiness
    {
    }
    public class CacheProductTypeBusiness<T> : CacheMemoryBusiness<T> where T : BusinessCustomerTypeData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (BusinessCustomerTypeData item in GeneralBusiness.LoadBusinessCustomerTypes())
            {
                cacheDictionary.TryAdd(item.Code, item);
            }
        }
    }
}
