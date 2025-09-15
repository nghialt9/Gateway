using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class CacheSettingProvider : DataProvider
    {
        public List<CacheSettingData> QueryCacheSetting(string pluginGUID)
        {
            Connector.AddParameter(PluginTable.PluginGUID, SqlDbType.VarChar, pluginGUID);
            Connector.ExecuteProcedure<CacheSettingData, List<CacheSettingData>>(
                "dbo.Cache_SP_QueryCacheSetting",
                out List<CacheSettingData> result);
            return result;
        }
    }
}