using System.Collections.Generic;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Functions
{
    public class CacheInquiryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cacheID = GetFieldValue(PluginFieldEnum.CacheID);
            string cacheKey = GetFieldValue(PluginFieldEnum.CacheKey);


            Dictionary<string, object> cacheDictionary;
            if (string.IsNullOrWhiteSpace(cacheKey))
            {
                cacheDictionary = CacheBase.GetCacheInfo(cacheID);
            }
            else
            {
                cacheDictionary = new Dictionary<string, object>();
                object item = CacheBase.Receive(cacheID, cacheKey);
                if (item != null)
                {
                    cacheDictionary.Add(cacheKey, item);
                }
            }


            Content = cacheDictionary;
            ResponseCode = ResponseEnum.Success;
        }
    }
}