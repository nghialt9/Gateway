using System.Collections.Generic;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    internal static class CacheSettingBusiness
    {
        public static List<CacheSettingData> QueryCacheSetting(string assemblyGUID)
        {
            return new CacheSettingProvider().QueryCacheSetting(assemblyGUID);
        }
    }
}