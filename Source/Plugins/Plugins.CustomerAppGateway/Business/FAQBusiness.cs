using System.Collections.Generic;

using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

namespace Plugins.CustomerAppGateway.Business
{
    public static class FAQBusiness
    {
        public static List<FAQData> GetByType(int type)
        {
            return FAQContext.GetByType(type);
        }
    }
}