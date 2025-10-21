using System;
using System.Collections.Generic;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ScheduleGateway.Providers
{
    public class F1ApplicationContext : DataContext
    {
        private static readonly string ConnectionString;

        private static readonly string ScriptLastUpdate = @"
            select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_LAST_UPDATE_FNC(:DateFrom,:DateEnd))    
        ";

        private static readonly string ScriptLastUpdateByApplicationNumber = @"
            Select
                Stage.ID,
                Stage.STAGE_NAME StageName,
                Stage.APPLICATION_ID ApplicationID,
                Stage.CREATION_TIME_STAMP CreationTimeStamp
            From
                {0}.{1}APP_PROCESSING_STEP_DATA Stage
                Inner Join
                    {0}.{1}LOAN_APPLICATION App
                        On Stage.APPLICATION_ID = App.ID
            Where         
                App.APPLICATION_NUMBER=:ApplicationNumber
                And Stage.ID In (
                    Select
                        Max(Stage.ID)
                    From 
                        {0}.{1}APP_PROCESSING_STEP_DATA Stage
                        Inner Join
                            {0}.{1}LOAN_APPLICATION App
                                On Stage.APPLICATION_ID = App.ID
                    Where
                        App.APPLICATION_NUMBER=:ApplicationNumber
                    Group By
                        APPLICATION_ID
                )";

        private static readonly string ScriptSyncData = @"
            select * from table  (SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_SYNC_DATA_FNC(:List_Stage_id))
        ";

        private static readonly string ScriptGetComments = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGW_GET_COMMENT_FNC(:RowCount,:ApplicationNumber))
        ";

        private static readonly string ScriptGetRejectData = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_REJECT_DATA_FNC(:ApplicationNumber))  
        ";

        private static readonly string ScriptGetCancelData = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_CANCEL_DATA_FNC(:ApplicationNumber))
        ";

        private static readonly string ScriptGetSendBackData = @"
           select * from table(SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_SENDBACK_DATA_FNC(:ApplicationNumber))
        ";

        private static readonly string ScriptGetPostFeeSMSData = @"select * from table(SYS_DWH_PRD.EXT_ACCT_GET_SMS_FEE_FNC())";

        private static readonly string SqlQueryCMFFee =
            @"
                select ACCOUNT_NUMBER as AccountNumber,
                       PHONE_NUMBER as PhoneNumber,
                        DAILY_TAD as DailyTAD,
                        INVOICE_DATE as InvoiceDate,
                        NEXT_INVOICE_DATE as NextInvoiceDate,
                        PROCESS_DT as ProcessDate,
                        PRODUCT_ID as ProductID,
                        CREDIT_LIMIT as CreditLimit,
                        ACCOUNT_STATUS as AccountStatus,
                        CARD_STATUS as CardStatus,
                        CARD_EXPIRY_DATE as CardExpiryDate
                from table(sys_dwh_prd.api_data_intergration_pkg.get_auto_post_cmf_fee_fnc())
                where 
                1 = 1
                and Trunc(PROCESS_DT) = Trunc(sysdate) 
                and Trunc(NEXT_INVOICE_DATE) - 1 =  Trunc(sysdate)
                {0}
            ";


        private static readonly string SqlQueryCMFFeeLoyalty =
            @"
                select ACCOUNT_NUMBER as AccountNumber,
                       PHONE_NUMBER as PhoneNumber,
                        DAILY_TAD as DailyTAD,
                        INVOICE_DATE as InvoiceDate,
                        NEXT_INVOICE_DATE as NextInvoiceDate,
                        PROCESS_DT as ProcessDate,
                        PRODUCT_ID as ProductID,
                        CREDIT_LIMIT as CreditLimit,
                        ACCOUNT_STATUS as AccountStatus,
                        CARD_STATUS as CardStatus,
                        CARD_EXPIRY_DATE as CardExpiryDate
                from table(sys_dwh_prd.api_data_intergration_pkg.get_auto_post_cmf_fee_loyalty_fnc())
                where 
                1 = 1
                and Trunc(PROCESS_DT) = Trunc(sysdate) 
                and Trunc(NEXT_INVOICE_DATE) - 1 =  Trunc(sysdate)
                {0}
            ";



        static F1ApplicationContext()
        {
            bool isUseF1Replicate = PluginSetting.Get<bool>(PluginSettingEnum.IsUseF1Replicate);
            ConnectionString = isUseF1Replicate ? ConnectionEnum.DataWarehouse : ConnectionEnum.CAS;

            string schema = PluginSetting.Get(PluginSettingEnum.F1SchemaName);
            string prefix = PluginSetting.Get(PluginSettingEnum.F1PrefixName);

            ScriptLastUpdateByApplicationNumber = string.Format(ScriptLastUpdateByApplicationNumber, schema, prefix);
        }

        private F1ApplicationContext() : base(ConnectionString, DataProviderEnum.Oracle)
        {
            this.Database.CommandTimeout = 60;
        }


        public static List<F1ApplicationStepData> GetLastUpdate(DateTime dateFrom, DateTime dateTo)
        {
            List<F1ApplicationStepData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("DateFrom", dateFrom));
            parameters.Add(new OracleParameter("DateTo", dateTo));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1ApplicationStepData>(ScriptLastUpdate, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static F1ApplicationStepData GetLastUpdateByApplicationNumber(string applicationNumber)
        {
            F1ApplicationStepData result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1ApplicationStepData>(ScriptLastUpdateByApplicationNumber, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }

        public static List<F1ApplicationData> GetSyncData(List<long> applications)
        {
            List<F1ApplicationData> result;
            string sql = string.Format(@"{0}", string.Join(",", applications));

            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("List_Stage_id", sql));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database.SqlQuery<F1ApplicationData>(ScriptSyncData, parameters.ToArray()).ToList();
            }

            return result;
        }

        public static List<F1CommentData> GetComments(string applicationNumber, int rowCount = 5)
        {
            List<F1CommentData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));
            parameters.Add(new OracleParameter("RowCount", rowCount));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1CommentData>(ScriptGetComments, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static F1DecisionData GetRejectData(string applicationNumber)
        {
            F1DecisionData result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1DecisionData>(ScriptGetRejectData, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }

        public static F1DecisionData GetCancelData(string applicationNumber)
        {
            F1DecisionData result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1DecisionData>(ScriptGetCancelData, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }

        public static F1DecisionData GetSendBackData(string applicationNumber)
        {
            F1DecisionData result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<F1DecisionData>(ScriptGetSendBackData, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }

        public static List<PostFeeSMSData> GetPostFeeSMSData()
        {
            List<PostFeeSMSData> result;

            using (F1ApplicationContext context = new F1ApplicationContext())
            {
                result = context.Database
                    .SqlQuery<PostFeeSMSData>(ScriptGetPostFeeSMSData)
                    .ToList();
            }

            return result;
        }

        public static List<CMFFeeData> GetCMFFeeData(string productCondition, List<string> productIdList, bool isLoyalty = false)
        {
            using (F1ApplicationContext provider = new F1ApplicationContext())
            {
                string sqlQuery = string.Empty;
                try
                {
                    string baseQuery = isLoyalty ? SqlQueryCMFFeeLoyalty : SqlQueryCMFFee;

                    if (productCondition == "NONE" || FunctionBase.IsAllNullOrWhiteSpace(productCondition))
                    {
                        sqlQuery = baseQuery.Replace("{0}", "");
                    }
                    else if (productCondition == "IN")
                    {
                        sqlQuery = string.Format(baseQuery, $"and PRODUCT_ID IN ({string.Join(",", productIdList)})");
                    }
                    else if (productCondition == "NOT_IN")
                    {
                        sqlQuery = string.Format(baseQuery, $" and PRODUCT_ID NOT IN ({string.Join(",", productIdList)})");
                    }

                    return provider.Database
                        .SqlQuery<CMFFeeData>(sqlQuery).ToList();
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                    return new List<CMFFeeData>();
                }
            }
        }
    }
}