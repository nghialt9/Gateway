using System;
using System.Collections.Generic;
using System.Threading;
using System.Timers;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using Plugins.ScheduleGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using Timer = System.Timers.Timer;

namespace Plugins.ScheduleGateway.Business
{
    public static class TiktokBusiness
    {
        internal static readonly Timer TimerCallbackAccountChange;
        private static readonly Semaphore SemaphoreCallbackAccountChange = new Semaphore(10, 10, FunctionBase.GetGUID());
        public static int BatchSizeGet;

        static TiktokBusiness()
        {
            TimerCallbackAccountChange = new Timer(UnitEnum.Minute * 1);
            TimerCallbackAccountChange.Elapsed += ProcessOnCallbackAccountChange;
            TimerCallbackAccountChange.AutoReset = true;
            TimerCallbackAccountChange.Start();
        }

        public static void Initialize()
        {
        }

        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            Thread thread = new Thread(() =>
            {
                try
                {
                    threadStart();
                }
                finally { semaphore.Release(); }
            });
            return thread;
        }

        private static void ProcessOnCallbackAccountChange(object source, ElapsedEventArgs e)
        {
            TimerCallbackAccountChange.Stop();

            try
            {
                int dateImport = FunctionBase.ConvertToInteger(FunctionBase.GetCurrentDate());
                List<AccountChangeData> accountChangeDatas = PaymentContext.GetAccountChanges(dateImport, BatchSizeGet);
                while (accountChangeDatas.Count > 0)
                {
                    foreach (AccountChangeData accountChangeData in accountChangeDatas)
                    {
                        // Split Thread
                        Thread thread = SpawnThread(
                            SemaphoreCallbackAccountChange,
                            () =>
                            {
                                Callback(accountChangeData);
                                //Update account close to DOP
                                if (accountChangeData.UserStatus.ToUpper() == "CLOSED")
                                {
                                    SendNotification("", new { accountChangeData.AccountNumber, SyncFlag = 4 });
                                }
                            });
                        thread.Start();
                    }

                    accountChangeDatas = PaymentContext.GetAccountChanges(dateImport, BatchSizeGet);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerCallbackAccountChange.Start();
            }
        }

        public static bool Callback(AccountChangeData accountChangeData)
        {
            object data = new
            {
                user_id = accountChangeData.UserId,
                version = accountChangeData.Version,
                change_type = accountChangeData.ChangeType,
                user_status = accountChangeData.UserStatus,
                total_credit_amount = accountChangeData.TotalCreditAmount,
                available_credit_amount = accountChangeData.AvailableCreditAmount,
                used_credit_amount = accountChangeData.UsedCreditAmount,
                freeze_credit_amount = accountChangeData.FreezeCreditAmount,
                overpaid_balance_amount = accountChangeData.OverpaidBalanceAmount,
                currency = accountChangeData.Currency
            };

            string content = FunctionBase.Serialize(data);
            string router = "/callback/credit/standard/account_change/v1";
            return new TikTokService(FunctionBase.GetGUID()).Send(content, router);
        }

        public static bool SendNotification(string requestID, object content)
        {
            if (string.IsNullOrWhiteSpace(requestID))
            {
                requestID = FunctionBase.GetGUID();
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.DOPCardCallback;
            requestInfo.Data = FunctionBase.Serialize(content);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}
