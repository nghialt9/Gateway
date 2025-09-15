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
    public class CacheFinancialCompanyBusiness
    {
    }
    public class CacheFinancialCompanyBusiness<T> : CacheMemoryBusiness<T> where T : FinancialCompanyData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (FinancialCompanyData item in GeneralBusiness.LoadFinancialCompanies())
            {
                cacheDictionary.TryAdd(item.CompanyName, item);
            }
        }
    }
}
