using System;
using System.Collections.Generic;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.CMSGateway.Providers
{
    public class TransactionContext : DataContext
    {
        static TransactionContext()
        {
            System.Data.Entity.Database.SetInitializer<StatementContext>(null);
        }

        public TransactionContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
        }


        private static readonly string SqlQueryTransactions = @"
            select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_TRANSACTION_FROM_TO_FNC(:DebtAccountNumber,:DebtDateFrom,:DebtDateTo,:PayAccountNumber,:PayDateFrom,:PayDateTo))
        ";

        public static List<TransactionData> SearchTransactions(
            string accountNumber,
            DateTime dateFrom,
            DateTime dateTo)
        {
            List<TransactionData> list;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("DebtAccountNumber", accountNumber));
            parameters.Add(new OracleParameter("DebtDateFrom", dateFrom));
            parameters.Add(new OracleParameter("DebtDateTo", dateTo));

            parameters.Add(new OracleParameter("PayAccountNumber", accountNumber));
            parameters.Add(new OracleParameter("PayDateFrom", dateFrom));
            parameters.Add(new OracleParameter("PayDateTo", dateTo));

            using (TransactionContext context = new TransactionContext())
            {
                list = context.Database
                    .SqlQuery<TransactionData>(SqlQueryTransactions, parameters.ToArray())
                    .OrderByDescending(item => item.TransactionDateTime)
                    .ToList();
            }

            return list;
        }


        private static readonly string SqlGetCMSInstalmentLoanDetail = @"
            select sys_dwh_prd.api_data_intergration_digital_pkg.get_list_detail_debt_conversion_func(:AccountNumber, :InstalmentLoanId) from dual
        ";

        public static InstalmentLoanDetail GetCMSInstalmentLoanDetailData(string instalmentLoanId, string accountNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.AccountNumber, accountNumber));
            parameters.Add(new OracleParameter(RequestFieldEnum.InstalmentLoanId, instalmentLoanId));

            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetCMSInstalmentLoanDetail, parameters.ToArray())
                    .FirstOrDefault();

                ODSRsponse<InstalmentLoanDetail> odsRsponse = FunctionBase.Deserialize<ODSRsponse<InstalmentLoanDetail>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data;
                }

                return null;
            }
        }


        private static readonly string SqlGetCMSInstalmentLoanList = @"
            select sys_dwh_prd.api_data_intergration_digital_pkg.get_list_debt_conversion_func(:AccountNumber, :CardId, :InstalmentLoanStatus, :FromDate, :ToDate) from dual
        ";

        public static InstalmentLoanListData GetCMSInstalmentLoanListData(string accountNumber, string cardId, string instalmentStatus, string fromDate, string toDate)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.AccountNumber, accountNumber));
            parameters.Add(new OracleParameter(RequestFieldEnum.CardId, cardId));
            parameters.Add(new OracleParameter(RequestFieldEnum.InstalmentLoanStatus, instalmentStatus));
            parameters.Add(new OracleParameter(RequestFieldEnum.FromDate, fromDate));
            parameters.Add(new OracleParameter(RequestFieldEnum.ToDate, toDate));

            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetCMSInstalmentLoanList, parameters.ToArray())
                    .FirstOrDefault();

                ODSRsponse<InstalmentLoanListData> odsRsponse = FunctionBase.Deserialize<ODSRsponse<InstalmentLoanListData>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data;
                }

                return null;
            }
        }

        private static readonly string SqlGetStatementTransactionList = @"
            select sys_dwh_prd.api_data_intergration_digital_pkg.get_info_transaction_at_invoice_func (:AccountNumber, :CardId, :YearMonth) from dual
        ";

        public static StatementTransactionData GetStatementTransactionListData(string accountNumber, string cardId, string yearMonth)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.AccountNumber, accountNumber));
            parameters.Add(new OracleParameter(RequestFieldEnum.CardId, cardId));
            parameters.Add(new OracleParameter(RequestFieldEnum.YearMonth, yearMonth));

            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetStatementTransactionList, parameters.ToArray())
                    .FirstOrDefault();

                ODSRsponse<StatementTransactionData> odsRsponse = FunctionBase.Deserialize<ODSRsponse<StatementTransactionData>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data;
                }

                return null;
            }
        }

        private static readonly string SqlGetStatementTransactionNonList = @"
            select sys_dwh_prd.api_data_intergration_digital_pkg.get_info_transaction_before_invoice_func(:AccountNumber) from dual
        ";

        public static List<TransactionData> GetStatementTransactionNonListData(string accountNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.AccountNumber, accountNumber));

            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetStatementTransactionNonList, parameters.ToArray())
                    .FirstOrDefault();
                ODSRsponse<List<TransactionData>> odsRsponse = FunctionBase.Deserialize<ODSRsponse<List<TransactionData>>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data;
                }

                return null;
            }
        }

        private static readonly string SqlGetProductIdDigitalCard = @"
            select sys_dwh_prd.api_data_intergration_pkg.get_list_product_info_func(:ProductIds) from dual
        ";

        public static List<DigitalProductId> VerifyDigitalCardProductId(string productIds)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.ProductIds, productIds));
            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetProductIdDigitalCard, parameters.ToArray())
                    .FirstOrDefault();
                LogController.LogInfo($"VerifyDigitalCardProductId: {result}");
                ODSRsponse<List<DigitalProductId>> odsRsponse = FunctionBase.Deserialize<ODSRsponse<List<DigitalProductId>>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data;
                }

                return null;
            }
        }

        private static readonly string SqlGetInstalmentLoanStatus = @"
            select sys_dwh_prd.api_data_intergration_digital_pkg.get_check_list_orginator_refnum_func(:AccountNumber, :OperationType, :ListTransactionRef) from dual
        ";

        public static List<InstalmentLoanStatus> GetInstalmentLoanStatus(string accountNumber, string listTransactionRef, string operationType)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter(RequestFieldEnum.AccountNumber, accountNumber));
            parameters.Add(new OracleParameter(RequestFieldEnum.OperationType, operationType));
            parameters.Add(new OracleParameter(RequestFieldEnum.ListTransactionRef, listTransactionRef));
            using (TransactionContext context = new TransactionContext())
            {
                string result = context.Database
                    .SqlQuery<string>(SqlGetInstalmentLoanStatus, parameters.ToArray())
                    .FirstOrDefault();
                LogController.LogInfo($"GetInstalmentLoanStatus: {result}");
                ODSRsponse<InstalmentLoanStatusData> odsRsponse = FunctionBase.Deserialize<ODSRsponse<InstalmentLoanStatusData>>(result);

                if (odsRsponse.Code == 200)
                {
                    return odsRsponse.Data.InstalmentLoanStatus;
                }

                return null;
            }
        }
    }
}
