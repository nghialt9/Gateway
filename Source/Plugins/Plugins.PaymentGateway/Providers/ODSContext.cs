using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ConnectionEnum = Plugins.PaymentGateway.Enum.ConnectionEnum;

namespace Plugins.PaymentGateway.Providers
{
    public class ODSContext : DataContext
    {
        private static readonly string ScriptGetFee =
            "Select SYS_DWH_PRD.get_repayment_fee_by_merchant_fun(:i_merchant_name) from dual";

        private static readonly string ScriptPaymentHistory =
            "select * from table(SYS_DWH_PRD.EXT_VAPP_GET_STATUS_PAID_INVOICE_HISTORY_FNC(:DateFrom, :DateTo, :AccountNumber))";

        private const string SqlQueryBalance = "Select SYS_DWH_PRD.get_account_balance_fun(:AccountNumber) from dual";

        public ODSContext() : base(ConnectionEnum.ODS, DataProviderEnum.Oracle)
        {
        }


        public static string QueryBalance(string accountNumber)
        {
            string result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));

            using (ODSContext context = new ODSContext())
            {
                result = context.Database
                    .SqlQuery<string>(SqlQueryBalance, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }

        public static VenderData GetFeeInfo(string vendor)
        {
            vendor = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(vendor.ToLower());
            string result;
            using (ODSContext provider = new ODSContext())
            {
                OracleParameter param = new OracleParameter("i_merchant_name ", vendor);
                result = provider.Database
                    .SqlQuery<string>(ScriptGetFee, param)
                    .FirstOrDefault();
            }

            return FunctionBase.Deserialize<VenderData>(result);
        }

        public static List<PaymentHistoryData> GetPaymentHistory(string accountNumber, string dateFrom, string dateTo)
        {
            List<PaymentHistoryData> result;
            using (ODSContext provider = new ODSContext())
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("DateFrom", dateFrom));
                parameters.Add(new OracleParameter("DateTo", dateTo));
                parameters.Add(new OracleParameter("AccountNumber", accountNumber));

                result = provider.Database
                    .SqlQuery<PaymentHistoryData>(ScriptPaymentHistory, parameters.ToArray()).ToList();
            }

            return result.OrderBy(p => p.INVOICE_MONTHKEY).ToList();
        }

        public static AccountInfoData GetAccountInfo(List<string> accountNumbers, string iTemplate = "basic_account_info")
        {
            try
            {
                string queryGetAccountInfo = @"
                select sys_dwh_prd.api_data_intergration_pkg.get_list_account_info_func(
                i_account_number_list => :AccountNumbers, 
                i_template => :ITemplate) from dual";

                List<object> parameters = new List<object>()
                {
                    new OracleParameter("AccountNumbers", string.Join(",", accountNumbers)),
                    new OracleParameter("ITemplate", iTemplate)
                };

                using (ODSContext context = new ODSContext())
                {
                    string result = context.Database.SqlQuery<string>(queryGetAccountInfo, parameters.ToArray())
                                                    .FirstOrDefault();

                    return FunctionBase.Deserialize<AccountInfoData>(result);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("GetAccountInfo get Error: " + ex);
                return null;
            }
        }

        public static CardData GetCardByAccountNumber(long accountNumber)
        {
            try
            {
                string queryCard = @"
                select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_CARD_FNC(:BalanceAccount,:AccountNumber))";

                CardData card;
                List<object> parameters = new List<object>
                {
                    new OracleParameter("BalanceAccount", accountNumber),
                    new OracleParameter("AccountNumber", accountNumber)
                };

                using (ODSContext context = new ODSContext())
                {
                    card = context.Database
                        .SqlQuery<CardData>(queryCard, parameters.ToArray())
                        .FirstOrDefault();
                }
                return card;
            }
            catch (Exception ex)
            {
                LogController.LogError("Error GetCardByAccountNumber: " + ex);
                return null;
            }

        }

        public static CheckExistsAppData CheckExistsApp(string applicationNumber)
        {
            try
            {
                string query = @"
                select sys_dwh_prd.api_data_intergration_pkg.check_exists_app_on_cms_fasmo_func(:ApplicationNumber) from dual";

                List<object> parameters = new List<object>
                {
                    new OracleParameter("ApplicationNumber", applicationNumber)
                };

                using (ODSContext context = new ODSContext())
                {

                    string result = context.Database
                        .SqlQuery<string>(query, parameters.ToArray())
                        .FirstOrDefault();
                    return FunctionBase.Deserialize<CheckExistsAppData>(result);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("Error CheckExistsApp: " + ex);
                return null;
            }
        }

    }
}