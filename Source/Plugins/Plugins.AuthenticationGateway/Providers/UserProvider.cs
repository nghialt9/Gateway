using System.Data;

using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Tables;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;

namespace Plugins.AuthenticationGateway.Providers
{
    public class UserProvider : DataProvider
    {
        public UserProvider() : base(ConnectionEnum.PortalModule)
        {
        }

        public DataTable GetUser(string userName)
        {
            Connector.AddParameter(UserTable.UserName, SqlDbType.NVarChar, userName);
            Connector.ExecuteProcedure("dbo.SW_AW_SP_GetUser", out DataTable result);
            return result;
        }

        public bool ClearUserUpdatePassword(string userName)
        {
            Connector.AddParameter(UserTable.UserName, SqlDbType.NVarChar, userName);
            Connector.ExecuteProcedure("dbo.SW_AW_SP_ClearUserUpdatePassword");
            return true;
        }

        public bool CreateUser(SQLParameters parameters)
        {
            foreach (SQLData data in parameters.Items)
            {
                Connector.AddParameter(data.Name, data.Type, data.Value);
            }

            Connector.ExecuteProcedure("dbo.SW_AW_SP_CreateUser", out string result);
            return int.Parse(result) > 0;
        }
    }
}