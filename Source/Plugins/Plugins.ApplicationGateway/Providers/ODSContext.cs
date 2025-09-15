using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Providers
{
    public class ODSContext : DataContext
    {
        private ODSContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
            this.Database.CommandTimeout = 60;
        }


        private static string ScriptAvoidDuplicate = @"
            select * from table(SYS_DWH_PRD.EXT_APPLICATIONGW_AVOID_DUPLICATE_FNC(:IdentityNumber,:PhoneNumber))
        ";

        private static string ScriptBranchCodeQuery = @"
            select * from table(SYS_DWH_PRD.EXT_APPLICATIONGATEWAY_QUERY_BRANCH_CODE_FNC(:ApplicationNumber))
        ";

        private static string ScriptLastUpdateByApplicationNumber = @"
            select * from table(SYS_DWH_PRD.EXT_AUTO_APPROVEDGW_APP_STATUS_FUNC(:ApplicationNumber, :RowCount))
        ";

        public static List<ApplicationDuplicateData> GetDuplicateData(string identityNumber, string phoneNumber)
        {
            List<ApplicationDuplicateData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("IdentityNumber", identityNumber));
            parameters.Add(new OracleParameter("PhoneNumber", phoneNumber));

            using (ODSContext context = new ODSContext())
            {
                result = context.Database
                    .SqlQuery<ApplicationDuplicateData>(ScriptAvoidDuplicate, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static string QueryBranchCode(string applicationNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (ODSContext context = new ODSContext())
            {
                return context.Database
                    .SqlQuery<string>(ScriptBranchCodeQuery, parameters.ToArray())
                    .FirstOrDefault();
            }
        }


        private static readonly string ScriptIsPhoneExistOnF1 = @"
                select TOTAL_COUNT from table(SYS_DWH_PRD.EXT_CMSGATEWAY_GET_TOTAL_BY_PHONE_NUMBER_FNC(:PhoneNumber))
            ";

        public static bool IsPhoneExist(string phoneNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", phoneNumber));

            using (ODSContext context = new ODSContext())
            {
                return context.Database
                    .SqlQuery<int>(ScriptIsPhoneExistOnF1, parameters.ToArray())
                    .FirstOrDefault() > 0;
            }
        }

        private static readonly string ScriptMFMDataQuery = @"
                select * from table (SYS_DWH_PRD.EXT_APPLICATIONGW_GET_APP_BY_PTKD_INFO_FNC (:ApplicationNumber))";

        public static MGMData QueryMGMData(string applicationNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (ODSContext context = new ODSContext())
            {
                return context.Database
                    .SqlQuery<MGMData>(ScriptMFMDataQuery, parameters.ToArray())
                    .FirstOrDefault();
            }
        }

        public static List<F1ApplicationStepData> GetLastUpdateByApplicationNumber(string applicationNumber)
        {
            List<F1ApplicationStepData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));
            parameters.Add(new OracleParameter("RowCount", 10));

            using (ODSContext context = new ODSContext())
            {
                result = context.Database
                    .SqlQuery<F1ApplicationStepData>(ScriptLastUpdateByApplicationNumber, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        private static readonly string SqlQueryCIFNumber = @"
            Select SYS_DWH_PRD.GET_ID_CUSTOMER(:CustomerNumber) as ID from dual";

        public static long GetCIFNumber(string customerNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CustomerNumber", customerNumber));

            long result;
            try
            {
                using (ODSContext context = new ODSContext())
                {
                    result = context.Database
                        .SqlQuery<long>(SqlQueryCIFNumber, parameters.ToArray())
                        .FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return 0;
            }

        }

        private static readonly string SqlQuerySchemeLimit = @"
            select * from table(SYS_DWH_PRD.ext_cmsgateway_scheme_by_application_number_fun(:ApplicationNumber))";

        public static F1SchemeLimitData GetSchemeLimit(string applicationNumber)
        {
            F1SchemeLimitData result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (ODSContext context = new ODSContext())
            {
                result = context.Database
                    .SqlQuery<F1SchemeLimitData>(SqlQuerySchemeLimit, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }
        private static string ScriptGetTicketPromotion = @"
            select sys_dwh_prd.api_integration_pkg.ext_getticketpromotion_func(:AccountNumber, :CampaignName) from dual";

        public static TicketPromotionResponse GetGetTicketPromotion(string accountNumber, string campaignName)
        {
            TicketPromotionResponse result;
            string res = string.Empty;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));
            parameters.Add(new OracleParameter("CampaignName", campaignName));
            try
            {
                using (ODSContext context = new ODSContext())
                {
                    res = context.Database
                        .SqlQuery<string>(ScriptGetTicketPromotion, parameters.ToArray())
                        .FirstOrDefault();
                }
                if (string.IsNullOrEmpty(res))
                {
                    return null;
                }
                result = JsonConvert.DeserializeObject<TicketPromotionResponse>(res);
                if (!string.IsNullOrEmpty(result.DateFrom))
                {
                    result.DateFrom = DateTime.Parse(result.DateFrom).ToString("dd/MM/yyyy HH:mm:ss");
                }
                if (!string.IsNullOrEmpty(result.DateFrom))
                {
                    result.DateTo = DateTime.Parse(result.DateTo).ToString("dd/MM/yyyy HH:mm:ss");
                }
                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }

        private static string ScriptCheckCMSExistByApplicationNumber = @"
             select sys_dwh_prd.api_data_intergration_pkg.check_exists_app_on_cms_fasmo_func(:ApplicationNumber) from dual
        ";
        public static bool CheckExistCMSByApplicationNumber(string applicationNumber)
        {
            int isOnCMS = 0;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (ODSContext context = new ODSContext())
            {

              string  result = context.Database.SqlQuery<string>(ScriptCheckCMSExistByApplicationNumber, parameters.ToArray())
                    .FirstOrDefault();
                isOnCMS = FunctionBase.Deserialize<ODSCheckCMSResponse>(result).IsOnCms;
            }

            return isOnCMS == 0;
        }
    }
}
