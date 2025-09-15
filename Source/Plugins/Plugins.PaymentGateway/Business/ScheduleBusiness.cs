using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Timers;

using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models.DebtConversion;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using Timer = System.Timers.Timer;

namespace Plugins.PaymentGateway.Business
{
    public class ScheduleBusiness
    {
        private static readonly Timer ScheduleTimer;
        private static readonly Timer TimerDebtConversion;
        private static DebtConversionConfig Config;

        public static void Initialize()
        {
        }

        static ScheduleBusiness()
        {
            try
            {
                bool isEnable = PluginSetting.Get<bool>(PluginSettingEnum.IsEnablePaymentSchedule);

                if (isEnable)
                {
                    int interval = PluginSetting.Get<int>(PluginSettingEnum.PaymentScheduleInterval);

                    // Timer run every minute to execute fileBusiness
                    ScheduleTimer = new Timer(UnitEnum.Minute * interval);
                    ScheduleTimer.Elapsed += OnScheduleProcess;
                    ScheduleTimer.AutoReset = true;
                    ScheduleTimer.Start();
                }

                // feat: debt conversion
                Config = CacheBase.Receive<DebtConversionConfig>(CacheKeyNameEnum.DebtConversionConfig);
                if (Config == null || Config.IsDisableSchedule)
                {
                    LogController.LogInfo("DebtConversion schedule is disabled...");
                }
                else
                {
                    TimerDebtConversion = new Timer(UnitEnum.Minute * Config.MinutesCycleSchedule);
                    TimerDebtConversion.Elapsed += ProcessDebtConversion;
                    TimerDebtConversion.AutoReset = true;
                    TimerDebtConversion.Start();
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        private static void ProcessDebtConversion(object sender, ElapsedEventArgs e)
        {
            TimerDebtConversion.Stop();
            LogController.LogInfo("ProcessDebtConversion is processing...");
            try
            {
                Config = CacheBase.Receive<DebtConversionConfig>(CacheKeyNameEnum.DebtConversionConfig);
                if (Config == null || Config.IsDisableSchedule)
                {
                    LogController.LogInfo("DebtConversion schedule is disabled...");
                    return;
                }

                List<long> ids = CacheBase.Receive<DebtConversionProcessData>()
                    .Where(a => a.ExecuteAt <= DateTime.Now && a.RetryTime >= 0)
                    .Select(x => x.Id)
                    .ToList();
                if (ids == null || ids.Count == 0)
                {
                    LogController.LogInfo("processDatas is empty.");
                    return;
                }


                DebtConversionRequest request = new DebtConversionRequest
                {
                    Ids = ids,
                    Type = DebtConversionTypeEnum.Retry
                };

                DebtConversionBusiness.ConvertPrincipalDebt(FunctionBase.GetGUID(), request, out _);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            finally
            {
                TimerDebtConversion.Start();
                LogController.LogInfo("TimerDebtConversion is starting again...");
            }
        }

        /// <summary>
        /// Run isolate thread to Progress import file
        /// </summary>
        public static void OnScheduleProcess(object sender, ElapsedEventArgs args)
        {
            ScheduleTimer.Stop();

            long totalRecords = 0;
            bool isRun = false;
            bool result = false;
            StringBuilder logMessage = new StringBuilder(Environment.NewLine);

            try
            {
                bool isRunPayoo = PayooBusiness.IsRun();
                bool isRunVNPost = VNPostBusiness.IsRun();

                isRun = isRunPayoo || isRunVNPost;
                if (isRun == false)
                {
                    return;
                }

                logMessage.AppendLine("Payment Schedule: Start.");

                if (isRunPayoo)
                {
                    // Import Payoo transactions
                    result = PayooBusiness.ImportFile(out totalRecords);
                    logMessage.AppendLine($"Payment Schedule: Import {totalRecords} transactions from PAYOO.");
                }

                if (isRunVNPost)
                {
                    // Import VNPost transactions
                    result = VNPostBusiness.ImportFile(out totalRecords) || result;
                    logMessage.AppendLine($"Payment Schedule: Import {totalRecords} transactions from VNPOST.");
                }

                // PROCESS TRANSACTIONS
                if (result)
                {
                    TransactionFileBusiness.ProcessTransactions(out totalRecords);
                    logMessage.AppendLine($"Payment Schedule: Process total {totalRecords} transactions.");
                }

                logMessage.AppendLine("Payment Schedule: Stop.");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                logMessage.AppendLine("Payment Schedule: Stop with exception.");
            }
            finally
            {
                if (isRun)
                {
                    LogController.LogInfo(logMessage.ToString());
                }

                ScheduleTimer.Start();
            }
        }
    }
}