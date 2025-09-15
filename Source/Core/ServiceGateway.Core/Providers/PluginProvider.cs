using System.Data;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class PluginProvider : DataProvider
    {
        public DataSet QueryListPlugins(string applicationGUID)
        {
            Connector.AddParameter(ApplicationTable.ApplicationGUID, SqlDbType.VarChar, applicationGUID);
            Connector.ExecuteProcedure("dbo.Plugin_SP_QueryListPlugins", out DataSet result);
            return result;
        }
    }
}