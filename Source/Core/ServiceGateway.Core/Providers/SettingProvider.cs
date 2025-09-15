using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class SettingProvider : DataProvider
    {
        public List<SettingData> QueryListSettings(string pluginGUID)
        {
            Connector.AddParameter(PluginTable.PluginGUID, SqlDbType.VarChar, pluginGUID);
            Connector.ExecuteProcedure<SettingData, List<SettingData>>(
                "dbo.Setting_SP_QueryListSettings",
                out List<SettingData> result);
            return result;
        }
    }
}