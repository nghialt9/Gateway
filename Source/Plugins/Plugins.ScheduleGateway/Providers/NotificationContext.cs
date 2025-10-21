using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using Oracle.ManagedDataAccess.Client;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.ScheduleGateway.Enum.ConnectionEnum;

namespace Plugins.ScheduleGateway.Providers
{
    public class NotificationContext : DataContext
    {
        private static readonly string ScriptNotificationTransaction = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGW_NOTIFY_TRANS_FNC(:DateFrom,:DateTo,:DateReversalFrom,:DateReversalTo))
        ";
        private static readonly string ScriptNotificationPaymentTransaction = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_NOTIFICATION_PAYMENT_TRANSACTION_FNC(:DateStart,:DateEnd))
        ";
        private static readonly string ScriptNotificationAccountChange = @"
            select * from table (acc_api_account_pkg.acc_change_callback_eod_fnc(i_rank => :Rank))
        ";
        private static readonly string ScriptNotificationInvoice = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGW_NOTIFY_INVOICE_FNC())
        ";
        private static readonly string ScriptListWrongPIN3Times = @"
            select * from table(SYS_DWH_PRD.EXT_SCHEDULEGATEWAY_LIST_WRONG_PIN_3_TIMES_FNC(:TransDate,:TimeFrom,:TimeTo))
        ";

        static NotificationContext()
        {
        }

        private NotificationContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
            this.Database.CommandTimeout = 300;
        }

        private NotificationContext(string connectionName, string providerName) 
            : base(connectionName, providerName)
        {
        }

        public DbSet<NotificationData> Notifications { get; set; }
        public DbSet<NotificationReminderData> Reminders { get; set; }

        public static List<NotificationData> GetSMSMessage(DateTime dateFrom, DateTime dateTo)
        {
            List<NotificationData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("DateFrom", dateFrom.ToString("yyyyMMddHHmmss")));
            parameters.Add(new OracleParameter("DateTo", dateTo.ToString("yyyyMMddHHmmss")));

            parameters.Add(new OracleParameter("DateReversalFrom", dateFrom.ToString("yyyyMMddHHmmss")));
            parameters.Add(new OracleParameter("DateReversalTo", dateTo.ToString("yyyyMMddHHmmss")));

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<NotificationData>(ScriptNotificationTransaction, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<NotificationData> GetSMSPaymentMessage(DateTime dateFrom, DateTime dateTo)
        {
            List<NotificationData> result;
            List<object> parameters = new List<object>();

            parameters.Add(new OracleParameter("DateStart", dateFrom));
            parameters.Add(new OracleParameter("DateEnd", dateTo));

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<NotificationData>(ScriptNotificationPaymentTransaction, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<string> GetActivationMessage(DateTime dateFrom, DateTime dateTo)
        {
            List<string> results = new List<string>();
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("DateFrom", dateFrom.ToString("yyyyMMddHHmmss")));
            parameters.Add(new OracleParameter("DateTo", dateTo.ToString("yyyyMMddHHmmss")));

            using (NotificationContext context = new NotificationContext())
            {
                List<PINChangeData> list = context.Database
                    .SqlQuery<PINChangeData>(ScriptPINChange, parameters.ToArray())
                    .ToList();
                foreach (PINChangeData item in list)
                {
                    int count = context.Database
                        .SqlQuery<int>(ScriptFirstPINChange, new OracleParameter("CardNumber", item.CardNumber))
                        .FirstOrDefault();
                    if (count == 1)
                    {
                        results.Add(item.MobileNumber);
                    }    
                }
            }

            return results;
        }

        private const string ScriptInsert = @"
            Declare @DateTime As BigInt = 
                CONVERT(BIGINT, CONVERT(VARCHAR(8), GetDate(), 112) + 
                replace(CONVERT(VARCHAR(8), GetDate(), 114), ':', ''));
            
            {0}
            ";

        private const string ScriptInsertNotification = @"
           Execute [dbo].[SMS_SP_InsertNotification]  
                @OriginalID = {0}, 
                @CIFNumber= '{1}', 
                @PhoneNumber= '{2}', 
                @Message= N'{3}', 
                @MessageType= N'{4}', 
                @IsNotify = 0, 
                @DateTimeOriginal = '{5}',
                @DateTimeCreate = @DateTime, 
                @DateTimeSync = @DateTime,
                @SystemType = N'{6}';
        ";

        private const string ScriptPINChange = @"
            SELECT DISTINCT trans.HPAN CardNumber
                , cref.MOBILE_PHONE MobileNumber
            FROM REPLICATE_USER.FE_CURR_TRANS trans
            JOIN REPLICATE_USER.FE_CREF_TAB cref ON trans.HPAN=cref.CREF_NO
            WHERE TO_CHAR(trans.UDATE) || LPAD(TO_CHAR(trans.TIME), 6, '0') BETWEEN :FromDate AND :ToDate
            AND trans.trans_type=751
            AND trans.resp=-1
            AND cref.MOBILE_PHONE IS NOT NULL
        ";

        private const string ScriptFirstPINChange = @"
            SELECT COUNT(*)
            FROM REPLICATE_USER.FE_CURR_TRANS trans
            WHERE HPAN=:CardNumber
            AND trans_type=751
            AND resp=-1
        ";

        private const string ScriptNotificationReminder = @"select * from SYS_DWH_PRD.RPT_VAPP_PD_V";

        public static bool InsertNotification(List<NotificationData> listNotifications)
        {
            try
            {
                StringBuilder script = new StringBuilder();
                foreach (NotificationData notify in listNotifications)
                {
                    string store = string.Format(ScriptInsertNotification,
                        notify.OriginalID, notify.CIFNumber, notify.PhoneNumber, 
                        notify.Message, notify.MessageType, notify.DateTimeOriginal, notify.SystemType);

                    script.AppendLine(store);
                }

                string sql = string.Format(ScriptInsert, script);
                using (NotificationContext context = 
                    new NotificationContext(ConnectionEnum.VietCreditApp, DataProviderEnum.SqlServer))
                {
                    context.Database.ExecuteSqlCommand(sql);
                }

                return true;
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return false;
            }
        }


        public static List<AccountChangeData> GetAccountChange(byte rank)
        {
            List<AccountChangeData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("Rank", rank));
            using (NotificationContext context = new NotificationContext(ConnectionEnum.CMS, DataProviderEnum.Oracle))
            {
                result = context.Database
                    .SqlQuery<AccountChangeData>(ScriptNotificationAccountChange, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<DebtReminderData> GetReminders()
        {
            List<DebtReminderData> result;
            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<DebtReminderData>(ScriptNotificationReminder)
                    .ToList();
            }

            return result;
        }

        public static List<NotificationReminderData> GetInvoices()
        {
            List<NotificationReminderData> result;
            List<object> parameters = new List<object>();

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<NotificationReminderData>(ScriptNotificationInvoice, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static bool CheckEOD()
        {
            List<object> parameters = new List<object>();
            using (NotificationContext context = new NotificationContext())
            {
                bool? result = context.Database
                    .SqlQuery<bool?>(@"SELECT Status FROM SYS_DWH_PRD.RPT_CMS_EOD_RESULT_V", parameters.ToArray())
                    .FirstOrDefault();
                if (result == null)
                {
                    return false;
                }
                return result.Value;
            }
        }

        private const string ScriptInsertReminder = @"
           Execute [dbo].[Notification_SP_InsertReminder]                  
                @CIFNumber       =  '{0}',
                @PhoneNumber     =  '{1}',
                @MessageTitle    = N'{2}',
                @MessageContent  = N'{3}',
                @MessageType     = N'{4}',                
                @DateImport      =   {5},
                @IsRead          =  '{6}',
                @DateTimeCreate = @DateTime;
        ";

        public static bool InsertReminderNotification(List<NotificationReminderData> notifications, string messageType = PluginFieldEnum.SMS_PD)
        {
            try
            {
                int max = notifications.Count;
                int count = 0;
                StringBuilder script = new StringBuilder();
                foreach (NotificationReminderData notify in notifications)
                {
                    if (notify == null)
                    {
                        max--;
                        if (count == max)
                        {
                            ExecuteInsert(script);
                            script = new StringBuilder();
                        }
                        continue;
                    }
                    
                    string store = string.Format(ScriptInsertReminder,
                        notify.CIFNumber, notify.PhoneNumber,
                        notify.MessageTitle, notify.MessageContent, messageType,
                        notify.DateImport, "0");

                    script.AppendLine(store);

                    ++count;
                    if (count % 100 == 0 || count == max)
                    {
                        ExecuteInsert(script);
                        script = new StringBuilder();
                        Thread.Sleep(1000);
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return false;
            }
        }

        public static bool InsertReminderNotification(List<DebtReminderData> notifications, string excDays, string messageType = PluginFieldEnum.SMS_PD)
        {
            int dateImport = FunctionBase.ConvertToInteger(DateTime.Now.ToString(PatternEnum.Date));
            try
            {
                notifications = FilterNotifications(excDays, notifications);
                int max = notifications.Count;
                int count = 0;
                StringBuilder script = new StringBuilder();
                foreach (DebtReminderData notify in notifications)
                {
                    if (notify == null)
                    {
                        max--;
                        if (count == max)
                        {
                            ExecuteInsert(script);
                            script = new StringBuilder();
                        }
                        continue;
                    }

                    string store = string.Format(ScriptInsertReminder,
                        notify.CIFNumber, notify.MobileNumber,
                        notify.FullName, notify.Message, messageType,
                        dateImport, notify.PDVAPP);

                    script.AppendLine(store);

                    ++count;
                    if (count % 100 == 0 || count == max)
                    {
                        ExecuteInsert(script);
                        script = new StringBuilder();
                        Thread.Sleep(1000);
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return false;
            }
        }

        // Hàm lọc notifications dựa trên excDays
        private static List<DebtReminderData> FilterNotifications(string excDays, List<DebtReminderData> notifications)
        {
            if (string.IsNullOrEmpty(excDays))
            {
                return notifications;
            }

            List<string> filters = excDays.Select(digit => $"_{digit}").ToList();

            // Lọc bỏ các record có PDVAPP chứa bất kỳ filter nào
            return notifications.Where(notify =>
                notify != null &&
                filters.Any(filter => notify.PDVAPP.Contains(filter)) == false
            ).ToList();
        }

        public static bool ExecuteInsert(StringBuilder script)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    string sql = string.Format(ScriptInsert, script);
                    using (NotificationContext context =
                        new NotificationContext(ConnectionEnum.VietCreditApp, DataProviderEnum.SqlServer))
                    {
                        context.Database.ExecuteSqlCommand(sql);
                    }
                    LogController.LogInfo("Insert Invoice: Success");
                    return true;
                }
                catch
                {
                    Thread.Sleep(10000);
                }
            }
            LogController.LogInfo("Insert Invoice: Failed");
            return false;
        }
        public static List<ResetPINCountNotiData> GetListToSendNotiResetPINCount(DateTime timeFrom, DateTime timeTo)
        {
            List<ResetPINCountNotiData> result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("TransDate", timeTo.ToString("yyyyMMdd")));
            parameters.Add(new OracleParameter("TimeFrom", timeFrom.ToString("HHmmss")));
            parameters.Add(new OracleParameter("TimeTo", timeTo.ToString("HHmmss")));

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<ResetPINCountNotiData>(ScriptListWrongPIN3Times, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static string InsertAppNotification(DebtReminderData debtReminderData)
        {
            string sql = "Execute [dbo].[SP_Notification_InsertReminder] @PhoneNumber, @Title, @ShortMessage, @Message, @CreatedBy, @Token OUTPUT";

            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "Token";
            outParameter.SqlDbType = SqlDbType.NVarChar;
            outParameter.Size = 4000;
            outParameter.Direction = ParameterDirection.Output;

            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("PhoneNumber", debtReminderData.PhoneNumber));
            parameters.Add(new SqlParameter("Title", debtReminderData.Title));
            parameters.Add(new SqlParameter("ShortMessage", debtReminderData.ShortMsg));
            parameters.Add(new SqlParameter("Message", debtReminderData.Message));
            parameters.Add(new SqlParameter("CreatedBy", debtReminderData.CreatedBy));
            parameters.Add(outParameter);


            using (NotificationContext context = new NotificationContext(ConnectionEnum.VietCreditApp, DataProviderEnum.SqlServer))
            {
                context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
            }

            return outParameter.Value == null || outParameter.Value == DBNull.Value ? string.Empty : (string)outParameter.Value;
        }

        private static readonly string ScriptPostFeeTTS = @"
            select * from table (acc_api_fee_pkg.post_fee_eod_fnc(i_rank => :Rank))
        ";

        public static List<TTSPostFeeData> GetPostFeeTTSData(string requestID, byte rank)
        {
            try
            {
                List<TTSPostFeeData> result;
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("Rank", rank));

                using (NotificationContext context = new NotificationContext(ConnectionEnum.CMS, DataProviderEnum.Oracle))
                {
                    result = context.Database
                        .SqlQuery<TTSPostFeeData>(ScriptPostFeeTTS, parameters.ToArray())
                        .ToList();
                    LogController.LogTrace(requestID, $"Response from CMS func: acc_api_fee_pkg.post_fee_eod_fnc rank: {rank} and result : {result.Count}");
                    return result;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }
    }
}