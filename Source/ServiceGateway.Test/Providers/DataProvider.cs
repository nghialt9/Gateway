using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;
using ServiceGateway.Test.Models;

namespace ServiceGateway.Test.Providers
{
    public class DataProvider : DataContext
    {
        public DataProvider() : base(GetAppConnection("ODSOracle", DataProviderEnum.Oracle))
        {
        }

        protected static DbConnection GetAppConnection(string connectionName, string providerName)
        {
            string connectionString = ConfigurationManager.ConnectionStrings[connectionName].ToString();
            DbConnection connection = DbProviderFactories.GetFactory(providerName).CreateConnection();

            if (connection != null)
            {
                connection.ConnectionString = connectionString;
            }

            return connection;
        }

        public static PaymentData GetPaymentInfo(string accountNumber)
        {
            PaymentData result;
            using (DataProvider provider = new DataProvider())
            {
                OracleParameter param = new OracleParameter("i_account_number ", accountNumber);
                OracleParameter outParameter = new OracleParameter("result", OracleDbType.RefCursor, ParameterDirection.Output);
                result = provider.Database.SqlQuery<PaymentData>(
                        "Begin BA_DEPT.RPT_BALANCE_INQUIRED_INTERFACE_PRC(:i_account_number, :result); End;", param, outParameter)
                    .FirstOrDefault();
            }

            return result;
        }
    }
}