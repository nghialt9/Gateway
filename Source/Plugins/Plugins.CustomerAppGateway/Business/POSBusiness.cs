using System.Collections.Generic;

using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

namespace Plugins.CustomerAppGateway.Business
{
    public static class POSBusiness
    {
        public static List<POSData> Search(POSSearchData posSearch)
        {
            return POSContext.Search(posSearch);
        }
    }
}