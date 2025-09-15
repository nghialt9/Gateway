using System.Data.Common;
using System.Data.Entity;
using System.Diagnostics;
using System.Reflection;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Providers
{
    public class DataContext : DbContext
    {
        public DataContext() : this(ConnectionEnum.ServiceGateway)
        {
        }

        public DataContext(string connectionName) : this(connectionName, DataProviderEnum.SqlServer)
        {
        }

        public DataContext(string connectionName, string providerName = DataProviderEnum.SqlServer) 
            : this(GetConnection(connectionName, providerName))
        {
        }

        public DataContext(DbConnection connection) : base(connection, true)
        {
            if (Debugger.IsAttached)
            {
                Database.Log = LogController.LogDebug;
            }

            MethodInfo method = typeof(Database).GetMethod(nameof(Database.SetInitializer));
            if (method != null)
            {
                method = method.MakeGenericMethod(GetType());
                method.Invoke(Database, new object[] { null });
            }
        }

        protected static DbConnection GetConnection(string connectionName, string providerName)
        {
            string connectionString = ApplicationSetting.GetConnectionString(connectionName);
            DbConnection connection = DbProviderFactories.GetFactory(providerName).CreateConnection();

            if (connection != null)
            {
                connection.ConnectionString = connectionString;
            }

            return connection;
        }
    }
}