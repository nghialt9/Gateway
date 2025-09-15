using System;
using System.Collections.Generic;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;

using ConnectionEnum = Plugins.CMSGateway.Enum.ConnectionEnum;

namespace Plugins.CMSGateway.Providers
{
    public class StatementContext : DataContext
    {
        static StatementContext()
        {
            System.Data.Entity.Database.SetInitializer<StatementContext>(null);
        }

        public StatementContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
        }

        private static readonly string SqlQueryTopInvoices = @"
            select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_INVOICE_FNC(:AccountID,:RowCount))
        ";

        private static readonly string SqlQueryStatement =
            @"
                select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_STATEMENT_FNC(:PreviousAccountID,:PreviousStatementDate,:AccountID,:StatementDate))  
            ";

        private static readonly string SqlQueryTransactions =
            @"
                select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_TRANSACTION_FNC(:DebtInvoiceID,:DebtAccountID,:PayInvoiceID,:PayAccountID))
            ";

        public static List<InvoiceData> GetTopInvoices(long accountID, int rowCount = 3)
        {
            List<InvoiceData> invoices;
            List<object> parameters = new List<object>();

            parameters.Add(new OracleParameter("AccountID", accountID));
            parameters.Add(new OracleParameter("RowCount", rowCount));
            using (CustomerContext provider = new CustomerContext())
            {
                invoices = provider.Database
                    .SqlQuery<InvoiceData>(SqlQueryTopInvoices, parameters.ToArray())
                    .ToList();
            }

            return invoices;
        }

        public static StatementData GetStatement(
            long accountID, 
            DateTime statementDate)
        {
            StatementData statement;
            DateTime previousStatementDate = statementDate.AddMonths(-1);

            List<object> statementParameters = new List<object>();
            statementParameters.Add(new OracleParameter("PreviousAccountID", accountID));
            statementParameters.Add(new OracleParameter("PreviousStatementDate", previousStatementDate));
            statementParameters.Add(new OracleParameter("AccountID", accountID));
            statementParameters.Add(new OracleParameter("StatementDate", statementDate));

            using (StatementContext provider = new StatementContext())
            {
                statement = provider.Database
                    .SqlQuery<StatementData>(SqlQueryStatement, statementParameters.ToArray())
                    .FirstOrDefault();

                if (statement == null ||
                    statement.InvoiceID == 0)
                {
                    return null;
                }

                List<object> transactionParameters = new List<object>();
                transactionParameters.Add(new OracleParameter("DebtInvoiceID", statement.InvoiceID));
                transactionParameters.Add(new OracleParameter("DebtAccountID", accountID));
                transactionParameters.Add(new OracleParameter("PayInvoiceID", statement.InvoiceID));
                transactionParameters.Add(new OracleParameter("PayAccountID", accountID));

                statement.Transactions = provider.Database
                    .SqlQuery<TransactionData>(SqlQueryTransactions, transactionParameters.ToArray())
                    .OrderByDescending(item => item.TransactionDateTime)
                    .ThenBy(item => item.TransactionType)
                    .ToList();
            }

            return statement;
        }
    }
}