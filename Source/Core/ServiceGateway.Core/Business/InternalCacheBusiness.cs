using System.Collections.Generic;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Business
{
    /// <summary>
    /// Use to maintains the data cached business.
    /// </summary>
    internal static class InternalCacheBusiness
    {
        /// <summary>
        /// Reload one item to cache.
        /// </summary>
        /// <param name="cacheName">The name of cache item.</param>
        /// <param name="cacheKey">The key of cache item.</param>
        /// <returns>The status of reload request.</returns>
        public static bool ReloadCache(string cacheName, string cacheKey)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add(PluginFieldEnum.CacheName, cacheName);
            parameters.Add(PluginFieldEnum.CacheKey, cacheKey);

            RequestData request = new RequestData();
            request.RequestID = FunctionBase.GetGUID();
            request.RequestDateTime = FunctionBase.GetCurrentDateTime();
            request.Function = "CacheReload";
            request.Data = FunctionBase.Serialize(parameters);

            return new InternalCacheService(request.RequestID).ReloadCache(request);
        }
    }
}