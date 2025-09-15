using System;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Functions
{
    public class CacheReloadFunction : MasterFunction
    {
        public override void Execute()
        {
            string cacheID = GetFieldValue(PluginFieldEnum.CacheID);
            string cacheName = GetFieldValue(PluginFieldEnum.CacheName);
            string cacheKey = GetFieldValue(PluginFieldEnum.CacheKey);

            if (string.IsNullOrWhiteSpace(cacheID))
            {
                Type cacheType = Type.GetType(cacheName);
                if (cacheType == null)
                {
                    return;
                }

                cacheID = FunctionBase.GetGUID(cacheType);
            }


            if (string.IsNullOrWhiteSpace(cacheKey))
            {
                CacheBase.Reload(cacheID);
            }
            else
            {
                CacheBase.Reload(cacheID, cacheKey);
            }
            ResponseCode = ResponseEnum.Success;
        }
    }
}