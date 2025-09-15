using LunarSoft.Library.Sql;
using ServiceGateway.Core.Extension;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Providers
{
    public abstract class DataProvider
    {
        private const int DefaultTimeout = 10;
        protected readonly SqlServerConnector Connector;


        protected DataProvider() : this(ConnectionEnum.ServiceGateway)
        {
        }

        protected DataProvider(string connectionName)
        {
            Connector = new SqlServerConnector(
                ApplicationSetting.GetConnectionString(connectionName),
                ApplicationSetting.Get(SettingEnum.DatabaseTimeout, DefaultTimeout));
        }
    }
}