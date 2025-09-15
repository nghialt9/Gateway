using System.Data;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class ProfileProvider : DataProvider
    {
        public DataTable QueryListProfiles(string applicationGUID)
        {
            Connector.AddParameter(ApplicationTable.ApplicationGUID, SqlDbType.VarChar, applicationGUID);
            Connector.ExecuteProcedure("dbo.Profile_SP_QueryListProfiles", out DataTable result);
            return result;
        }
    }
}