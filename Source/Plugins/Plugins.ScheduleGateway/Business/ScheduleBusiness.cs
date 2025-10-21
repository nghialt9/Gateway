using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Timers;
using Newtonsoft.Json;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using Plugins.ScheduleGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using Timer = System.Timers.Timer;

namespace Plugins.ScheduleGateway.Business
{
    public static class ScheduleBusiness
    {
        internal static readonly Timer TimerSyncApplication;
        private static readonly Semaphore SemaphoreSyncApplication = new Semaphore(1, 1, FunctionBase.GetGUID());

        internal static readonly Timer TimerSyncNotification;
        private static readonly Semaphore SemaphoreSyncNotification = new Semaphore(1, 1, FunctionBase.GetGUID());

        internal static readonly Timer TimerSyncPaymentNotification;
        private static readonly Semaphore SemaphoreSyncPaymentNotification = new Semaphore(1, 1, FunctionBase.GetGUID());

        internal static readonly Timer TimerSyncActivation;
        internal static readonly Timer TimerSyncAccountChange;

        internal static readonly Timer TimerSyncReminder;
        internal static readonly Timer TimerSyncInvoice;
        internal static readonly Timer TimerClean;

        private static readonly bool IsEnableAdjust;

        private static readonly int ResetRejectedAppPeriod = PluginSetting.Get<int>(PluginSettingEnum.ResetRejectedAppPeriod); 
        private static readonly int ResetPendingAppPeriod = PluginSetting.Get<int>(PluginSettingEnum.ResetPendingAppPeriod);

        internal static readonly Timer TimerResetPINCountNoti;
        private static readonly Semaphore SemaphoreResetPINCountNoti = new Semaphore(1, 1, FunctionBase.GetGUID());
        private static readonly string ResetPINCountNotiMessage;

        internal static readonly Timer TimerSyncStringee;

        internal static readonly Timer TimerPostFeeSMS;

        internal static readonly Timer TimerPostFeeCMF;
        internal static readonly Timer TimerPostFeeTTS;


        static ScheduleBusiness()
        {
            TimerSyncApplication = new Timer(UnitEnum.Minute * 5);
            TimerSyncApplication.Elapsed += ProcessOnSyncApplication;
            TimerSyncApplication.AutoReset = true;
            TimerSyncApplication.Start();

            TimerSyncNotification = new Timer(UnitEnum.Minute * 1);
            TimerSyncNotification.Elapsed += ProcessOnSyncNotification;
            TimerSyncNotification.AutoReset = true;
            TimerSyncNotification.Start();

            TimerSyncPaymentNotification = new Timer(UnitEnum.Minute * 30);
            TimerSyncPaymentNotification.Elapsed += ProcessOnSyncPaymentNotification;
            TimerSyncPaymentNotification.AutoReset = true;
            TimerSyncPaymentNotification.Start();

            TimerSyncReminder = new Timer(UnitEnum.Minute * 30);
            TimerSyncReminder.Elapsed += ProcessOnSyncReminder;
            TimerSyncReminder.AutoReset = true;
            TimerSyncReminder.Start();

            TimerSyncInvoice = new Timer(UnitEnum.Minute * 30);
            TimerSyncInvoice.Elapsed += ProcessOnSyncInvoice;
            TimerSyncInvoice.AutoReset = true;
            TimerSyncInvoice.Start();

            TimerClean = new Timer(UnitEnum.Minute * 30);
            TimerClean.Elapsed += ProcessOnClean;
            TimerClean.AutoReset = true;
            TimerClean.Start();

            TimerSyncActivation = new Timer(UnitEnum.Minute * 5);
            TimerSyncActivation.Elapsed += ProcessOnSyncActivation;
            TimerSyncActivation.AutoReset = true;
            TimerSyncActivation.Start();

            IsEnableAdjust = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableAdjust);

            ResetPINCountNotiMessage = PluginSetting.Get<string>(PluginSettingEnum.ResetPINCountNotiMessage);
            int intervalResetPINCount = PluginSetting.Get<int>(PluginSettingEnum.ResetPINCountNotiInterval);

            TimerResetPINCountNoti = new Timer(UnitEnum.Second * intervalResetPINCount);
            TimerResetPINCountNoti.Elapsed += ProcessOnResetPINCountNoti;
            TimerResetPINCountNoti.AutoReset = true;
            TimerResetPINCountNoti.Start();

            int intervalSyncStringee = PluginSetting.Get<int>(PluginSettingEnum.SyncStringeeInterval);
            TimerSyncStringee = new Timer(UnitEnum.Hour * intervalSyncStringee);
            TimerSyncStringee.Elapsed += ProcessSyncStringee;
            TimerSyncStringee.AutoReset = true;
            TimerSyncStringee.Start();

            int intervalPostFeeSMS = PluginSetting.Get<int>(PluginSettingEnum.PostFeeSMSInterval);
            TimerPostFeeSMS = new Timer(UnitEnum.Minute * intervalPostFeeSMS);
            TimerPostFeeSMS.Elapsed += ProcessPostFeeSMS;
            TimerPostFeeSMS.AutoReset = true;
            TimerPostFeeSMS.Start();

            int intervalPostFeeCMF = PluginSetting.Get<int>(PluginSettingEnum.PostFeeCMFInterval);
            TimerPostFeeCMF = new Timer(UnitEnum.Minute * intervalPostFeeCMF);
            TimerPostFeeCMF.Elapsed += ProcessPostFeeCMF;
            TimerPostFeeCMF.AutoReset = true;
            TimerPostFeeCMF.Start();

            TimerPostFeeCMF = new Timer(UnitEnum.Minute * intervalPostFeeCMF);
            TimerPostFeeCMF.Elapsed += ProcessPostFeeCMFLoyalty;
            TimerPostFeeCMF.AutoReset = true;
            TimerPostFeeCMF.Start();

            TimerSyncAccountChange = new Timer(UnitEnum.Minute * 30); //edit to hour or 30'
            TimerSyncAccountChange.Elapsed += ProcessOnAccountChange;
            TimerSyncAccountChange.AutoReset = true;
            TimerSyncAccountChange.Start();

            TimerPostFeeTTS = new Timer(UnitEnum.Minute * 30); //edit to hour or 30'
            TimerPostFeeTTS.Elapsed += ProcessPostFeeTTS;
            TimerPostFeeTTS.AutoReset = true;
            TimerPostFeeTTS.Start();
        }

        public static void Initialize()
        {
        }

        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void ProcessOnSyncApplication(object source, ElapsedEventArgs e)
        {
            TimerSyncApplication.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncApplication;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                // Init default date time execute if missing
                if (schedule.DateTimeExecute == 0)
                {
                    // Set default date to start date of current month
                    DateTime executeDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    schedule.DateTimeExecute = long.Parse(executeDateTime.ToString(PatternEnum.DateTime));
                }
                else if (
                    schedule.IsRewind &&
                    schedule.DateTimeExecute >= schedule.DateTimeRewind)
                {
                    DateTime nextDate = DateTime.Now.AddDays(1);
                    DateTime nextRewindDateTime = new DateTime(nextDate.Year, nextDate.Month, nextDate.Day, 6, 0, 0);
                    schedule.DateTimeRewind = long.Parse(nextRewindDateTime.ToString(PatternEnum.DateTime));

                    DateTime rewindDateTime = DateTime.Now.AddDays(schedule.RewindDays * -1);
                    DateTime executeDateTime = new DateTime(rewindDateTime.Year, rewindDateTime.Month, rewindDateTime.Day);
                    schedule.DateTimeExecute = long.Parse(executeDateTime.ToString(PatternEnum.DateTime));
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");
                int timeRangeInMinutes = schedule.RangeMinutes;

                Next:
                DateTime dateTimeCurrent = DateTime.Now;
                DateTime dateTimeFrom = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                DateTime dateTimeTo = dateTimeFrom.AddMinutes(timeRangeInMinutes);

                // If To Date Time > Current Date Time, Use Current Date Time
                if (dateTimeTo > dateTimeCurrent)
                {
                    dateTimeTo = dateTimeCurrent;
                }

                // Go Back 15 minutes to avoid ODS delay time
                dateTimeFrom = dateTimeFrom.AddMinutes(-30);

                DateTime dateTimeUtcFrom = dateTimeFrom.ToUniversalTime();
                DateTime dateTimeUtcTo = dateTimeTo.ToUniversalTime();
                string logTimeFrom = dateTimeFrom.ToString(PatternEnum.DateTimeDisplay);
                string logTimeTo = dateTimeTo.ToString(PatternEnum.DateTimeDisplay);

                List<F1ApplicationStepData> listApplications = ApplicationBusiness.GetLastUpdate(dateTimeUtcFrom, dateTimeUtcTo);
                LogController.LogTrace(requestID, $@"From {logTimeFrom}, To {logTimeTo}, Total: {listApplications.Count}");

                if (listApplications.Count == 0)
                {
                    goto End;
                }

                const int count = 10;
                List<long> listStorage = new List<long>();
                for (int i = 0; i < listApplications.Count; i++)
                {
                    listStorage.Add(listApplications[i].ID);

                    if ((i + 1) % count == 0)
                    {
                        List<long> listProcess = listStorage.ToList();
                        listStorage.Clear();

                        Thread thread = SpawnThread(
                            SemaphoreSyncApplication,
                            () =>
                            {
                                SyncApplication(listProcess);
                            });
                        thread.Start();
                    }
                }

                // Remain items < count
                if (listStorage.Count > 0)
                {
                    List<long> listProcess = listStorage.ToList();
                    Thread thread = SpawnThread(
                        SemaphoreSyncApplication,
                        () =>
                        {
                            SyncApplication(listProcess);
                        });
                    thread.Start();
                }

                // Update sync Status
                End:
                schedule.DateTimeExecute = long.Parse(dateTimeTo.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                // Go next?
                if (dateTimeTo < dateTimeCurrent)
                {
                    goto Next;
                }

                // Unlock sending status (Go back to 5 minutes from Current date time)
                DateTime dateTimeUnlock = DateTime.Now.AddMinutes(-5);
                ApplicationBusiness.UnlockData(dateTimeUnlock);

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncApplication.Start();
            }
        }

        private static void ProcessOnSyncNotification(object source, ElapsedEventArgs e)
        {
            TimerSyncNotification.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncNotification;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                // Init default date time execute if missing
                if (schedule.DateTimeExecute == 0)
                {
                    // Set default date to start date of current month
                    DateTime executeDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    schedule.DateTimeExecute = long.Parse(executeDateTime.ToString(PatternEnum.DateTime));
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");
                int timeRangeInMinutes = schedule.RangeMinutes;

                Next:
                DateTime dateTimeCurrent = DateTime.Now;
                DateTime dateTimeFrom = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMinutes(-2 * timeRangeInMinutes);
                DateTime dateTimeTo = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMinutes(timeRangeInMinutes);

                // If To Date Time > Current Date Time, Use Current Date Time
                if (dateTimeTo > dateTimeCurrent)
                {
                    dateTimeTo = dateTimeCurrent;
                }

                string logTimeFrom = dateTimeFrom.ToString(PatternEnum.DateTimeDisplay);
                string logTimeTo = dateTimeTo.ToString(PatternEnum.DateTimeDisplay);

                List<NotificationData> listNotifications = NotificationBusiness.GetSMSMessage(dateTimeFrom, dateTimeTo);
                LogController.LogTrace(requestID, $@"From {logTimeFrom}, To {logTimeTo}, Total: {listNotifications.Count}");
                LogController.LogInfo($@"{ScheduleEnum.SyncNotification} From {logTimeFrom}, To {logTimeTo}, Total: {listNotifications.Count}");

                if (listNotifications.Count == 0)
                {
                    goto End;
                }

                const int count = 50;
                List<NotificationData> listStorage = new List<NotificationData>();
                for (int i = 0; i < listNotifications.Count; i++)
                {
                    listStorage.Add(listNotifications[i]);

                    if ((i + 1) % count == 0)
                    {
                        List<NotificationData> listProcess = listStorage.ToList();
                        listStorage.Clear();

                        Thread thread = SpawnThread(
                            SemaphoreSyncNotification,
                            () =>
                            {
                                SyncNotification(listProcess);
                            });
                        thread.Start();
                    }
                }

                // Remain items < count
                if (listStorage.Count > 0)
                {
                    List<NotificationData> listProcess = listStorage.ToList();
                    Thread thread = SpawnThread(
                        SemaphoreSyncNotification,
                        () =>
                        {
                            SyncNotification(listProcess);
                        });
                    thread.Start();
                }

                // Update sync Status
                End:
                schedule.DateTimeExecute = long.Parse(dateTimeTo.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                // Go next?
                if (dateTimeTo < dateTimeCurrent)
                {
                    goto Next;
                }

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncNotification.Start();
            }
        }

        private static void ProcessOnSyncPaymentNotification(object source, ElapsedEventArgs e)
        {
            TimerSyncPaymentNotification.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncPaymentNotification;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                // Init default date time execute if missing
                if (schedule.DateTimeExecute == 0)
                {
                    // Set default date to start date of current month
                    DateTime executeDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    schedule.DateTimeExecute = long.Parse(executeDateTime.ToString(PatternEnum.DateTime));
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");
                int timeRangeInMinutes = schedule.RangeMinutes;

            Next:
                DateTime dateTimeCurrent = DateTime.Now;
                DateTime dateTimeFrom = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMinutes(-2 * timeRangeInMinutes);
                DateTime dateTimeTo = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMinutes(timeRangeInMinutes);

                // If To Date Time > Current Date Time, Use Current Date Time
                if (dateTimeTo > dateTimeCurrent)
                {
                    dateTimeTo = dateTimeCurrent;
                }

                string logTimeFrom = dateTimeFrom.ToString(PatternEnum.DateTimeDisplay);
                string logTimeTo = dateTimeTo.ToString(PatternEnum.DateTimeDisplay);

                List<NotificationData> listNotifications = NotificationBusiness.GetSMSPaymentMessage(dateTimeFrom, dateTimeTo);
                LogController.LogTrace(requestID, $@"From {logTimeFrom}, To {logTimeTo}, Total: {listNotifications.Count}");
                LogController.LogInfo($@"{ScheduleEnum.SyncPaymentNotification} From {logTimeFrom}, To {logTimeTo}, Total: {listNotifications.Count}");

                if (listNotifications.Count == 0)
                {
                    goto End;
                }

                const int count = 50;
                List<NotificationData> listStorage = new List<NotificationData>();
                for (int i = 0; i < listNotifications.Count; i++)
                {
                    listStorage.Add(listNotifications[i]);

                    if ((i + 1) % count == 0)
                    {
                        List<NotificationData> listProcess = listStorage.ToList();
                        listStorage.Clear();

                        Thread thread = SpawnThread(
                            SemaphoreSyncPaymentNotification,
                            () =>
                            {
                                SyncPaymentNotification(listProcess);
                            });
                        thread.Start();
                    }
                }

                // Remain items < count
                if (listStorage.Count > 0)
                {
                    List<NotificationData> listProcess = listStorage.ToList();
                    Thread thread = SpawnThread(
                        SemaphoreSyncPaymentNotification,
                        () =>
                        {
                            SyncPaymentNotification(listProcess);
                        });
                    thread.Start();
                }

            // Update sync Status
            End:
                schedule.DateTimeExecute = long.Parse(dateTimeTo.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                // Go next?
                if (dateTimeTo < dateTimeCurrent)
                {
                    goto Next;
                }

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncPaymentNotification.Start();
            }
        }

        private static void ProcessOnSyncReminder(object source, ElapsedEventArgs e)
        {
            TimerSyncReminder.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncReminder;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                if (schedule.RewindDays.ToString() == DateTime.Now.ToString(PatternEnum.Date))
                {
                    return;
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");

                if(SyncReminder(schedule.RangeDays.ToString())) schedule.RewindDays = int.Parse(DateTime.Now.ToString(PatternEnum.Date));

                // Update schedule data
                schedule.DateTimeExecute = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncReminder.Start();
            }
        }

        private static void ProcessOnSyncInvoice(object source, ElapsedEventArgs e)
        {
            TimerSyncInvoice.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncInvoice;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                if (dateTimeExecute.ToString(PatternEnum.Date) == DateTime.Now.ToString(PatternEnum.Date))
                {
                    return;
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");

                if (SyncInvoice())
                {
                    // Update schedule data
                    schedule.DateTimeExecute = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                    UpdateScheduleStatus(schedule);
                }

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncInvoice.Start();
            }
        }

        private static void ProcessOnClean(object source, ElapsedEventArgs e)
        {
            TimerClean.Stop();

            try
            {
                string scheduleName = ScheduleEnum.CleanApplication;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null || schedule.RangeDays <= 0)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                if (dateTimeExecute.ToString(PatternEnum.Date) == DateTime.Now.ToString(PatternEnum.Date))
                {
                    return;
                }

                LogController.LogInfo($"Begin Schedule for {scheduleName}");
                DateTime dateTimeExpirePending = DateTime.Now.AddDays(-1 * ResetPendingAppPeriod);

                ApplicationBusiness.CleanData(dateTimeExpirePending);
                LogController.LogInfo(
                    $"Process list applications pending before {dateTimeExpirePending.ToString(PatternEnum.DateTimeDisplay)}");

                DateTime dateTimeExpireRejected = DateTime.Now.AddMonths(-1 * ResetRejectedAppPeriod);

                ApplicationBusiness.CleanRejectedData(dateTimeExpireRejected);
                LogController.LogInfo(
                    $"Process list applications rejected before {dateTimeExpireRejected.ToString(PatternEnum.DateTimeDisplay)}");

                // Update Status
                schedule.DateTimeExecute = FunctionBase.GetDateTimeModify();
                UpdateScheduleStatus(schedule);
                LogController.LogInfo($"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerClean.Start();
            }
        }

        private static void ProcessOnSyncActivation(object source, ElapsedEventArgs e)
        {
            TimerSyncActivation.Stop();

            try
            {
                string scheduleName = ScheduleEnum.SyncActivation;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                // Init default date time execute if missing
                if (schedule.DateTimeExecute == 0)
                {
                    // Set default date to start date of current month
                    DateTime executeDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    schedule.DateTimeExecute = long.Parse(executeDateTime.ToString(PatternEnum.DateTime));
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");
                int timeRangeInMinutes = schedule.RangeMinutes;

            Next:
                DateTime dateTimeCurrent = DateTime.Now;
                DateTime dateTimeFrom = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMilliseconds(-2 * timeRangeInMinutes);
                DateTime dateTimeTo = FunctionBase.GetDate(schedule.DateTimeExecute.ToString()).AddMinutes(timeRangeInMinutes);

                // If To Date Time > Current Date Time, Use Current Date Time
                if (dateTimeTo > dateTimeCurrent)
                {
                    dateTimeTo = dateTimeCurrent;
                }

                string logTimeFrom = dateTimeFrom.ToString(PatternEnum.DateTimeDisplay);
                string logTimeTo = dateTimeTo.ToString(PatternEnum.DateTimeDisplay);

                List<string> listNotifications = NotificationBusiness.GetActivationMessage(dateTimeFrom, dateTimeTo);
                LogController.LogTrace(requestID, $@"From {logTimeFrom}, To {logTimeTo}, Total: {listNotifications.Count}");

                if (listNotifications.Count == 0)
                {
                    goto End;
                }

                SyncActivation(listNotifications);

            // Update sync Status
            End:
                schedule.DateTimeExecute = long.Parse(dateTimeTo.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                // Go next?
                if (dateTimeTo < dateTimeCurrent)
                {
                    goto Next;
                }

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncActivation.Start();
            }
        }

        private static void ProcessOnResetPINCountNoti(object source, ElapsedEventArgs e)
        {
            TimerResetPINCountNoti.Stop();

            try
            {
                string scheduleName = ScheduleEnum.NotiResetPINCount;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                DateTime timeNow = DateTime.Now;
                if (dateTimeExecute.ToString(PatternEnum.DateTime) == timeNow.ToString(PatternEnum.DateTime))
                {
                    LogController.LogInfo($"{scheduleName} return when dateTimeExecute = DateTime.Now");
                    return;
                }

                List<ResetPINCountNotiData> listCards = new List<ResetPINCountNotiData>();
                LogController.LogInfo($"{scheduleName} Query list card wrong PIN 3 times to send noti at: {timeNow}");
                if (dateTimeExecute.DayOfYear < timeNow.DayOfYear)
                {
                    string lastTimeOfDatePrevios = dateTimeExecute.ToString(PatternEnum.Date) + "235959";
                    listCards = NotificationContext.GetListToSendNotiResetPINCount(dateTimeExecute, FunctionBase.GetDate(lastTimeOfDatePrevios));

                    string startTimeOfDateNow = timeNow.ToString(PatternEnum.Date) + "000000";
                    List<ResetPINCountNotiData> listCardDateTime = NotificationContext.GetListToSendNotiResetPINCount(FunctionBase.GetDate(startTimeOfDateNow), timeNow);
                    listCards.AddRange(listCardDateTime);
                }
                else
                {
                    listCards = NotificationContext.GetListToSendNotiResetPINCount(dateTimeExecute, timeNow);
                }

                foreach (ResetPINCountNotiData card in listCards)
                {
                    Thread thread = SpawnThread(SemaphoreResetPINCountNoti, () =>
                    {
                        LogController.LogInfo($"{scheduleName} Send noti to introduce reset PIN Count to CIF: {card.CIFNumber}");
                        CreateResetPINCountNoti(card.CIFNumber);
                    });
                    thread.Start();
                }

                // Update schedule data
                schedule.DateTimeExecute = long.Parse(timeNow.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerResetPINCountNoti.Start();
            }
        }

        private static void CreateResetPINCountNoti(string cifNumber)
        {
            try
            {
                string phoneNumber = UserAccountContext.GetPhoneNumber(cifNumber);
                if (phoneNumber == null)
                {
                    LogController.LogInfo($"{cifNumber} Can not find phoneNumber in database");
                    return;
                }

                string requestID = FunctionBase.GetGUID();
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add("PhoneNumber", phoneNumber);
                content.Add("Content", ResetPINCountNotiMessage);
                content.Add("ShortMessage", ResetPINCountNotiMessage);
                content.Add("Type", "1");
                content.Add("ProductType", "1");

                NotificationBusiness.SendNotification(requestID, content);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreResetPINCountNoti.Release();
            }
        }

        private static void ProcessSyncStringee(object source, ElapsedEventArgs e)
        {
            TimerSyncStringee.Stop();

            try
            {
                List<StringeeTicketQuery> listVideoTickets = StringeeContext.GetNewVideoTickets();
                foreach (StringeeTicketQuery videoTicket in listVideoTickets)
                {
                    string requestID = Guid.NewGuid().ToString("N");

                    StringeeTicketData ticketData = new StringeeService(requestID).GetTicketData(videoTicket.TicketUniqueID.Trim());
                    StringeeSyncVideo(videoTicket, ticketData);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncStringee.Start();
            }
        }

        private static void StringeeSyncVideo(StringeeTicketQuery videoTicket, StringeeTicketData ticketData)
        {
            try
            {
                long now = FunctionBase.GetDateTimeModify();
                if (ticketData == null || ticketData?.Data.Rows.Count == 0)
                {
                    if (videoTicket.DateTimeExpire <= now)
                    {
                        StringeeContext.UpdateSyncToS3Success(videoTicket.TicketID);
                        return;
                    }
                    return;
                }

                // Remove record and image of ticketID in DB to sync all again
                StringeeContext.DeleteRecordTicket(videoTicket.TicketID);
                StringeeContext.DeleteImageTicket(videoTicket.TicketID);

                // Sync data to S3
                int totalRowSynchronized = 0;
                foreach (Row rowData in ticketData.Data.Rows)
                {
                    bool syncRecordResult = StringeeSyncRecord(rowData, videoTicket);

                    bool syncImageResult = StringeeSyncImage(rowData, videoTicket);

                    if (syncRecordResult == false || syncImageResult == false)
                    {
                        continue;
                    }

                    totalRowSynchronized++;
                }

                if (ticketData.Data.Rows.Count == totalRowSynchronized)
                {
                    StringeeContext.UpdateSyncToS3Success(videoTicket.TicketID);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        private static bool StringeeSyncRecord(Row rowData, StringeeTicketQuery videoTicket)
        {
            if (rowData.CallLogData == null)
            {
                return true;
            }

            if (rowData.CallLogData.Recorded == false)
            {
                return true;
            }

            List<string> listRecordSynchronized = new List<string>();

            foreach (VideoCallLog videoCall in rowData.VideoCallLog)
            {
                string pathFile =
                    $"{videoTicket.ApplicationNumber}_{videoTicket.TicketID}_{videoTicket.TicketUniqueID}_{videoCall.ID}.mp4";
                string urlVideo = new StringeeService(videoCall.ID).GetS3URL(videoCall.RecordingPath, "", pathFile, out bool IsUrlFound);

                //get key S3
                if (new AmazonService().IshasKeyS3(pathFile).Result && !FunctionBase.IsNullOrWhiteSpace(urlVideo))
                {
                    StringeeContext.SaveRecordTicket(StringeeBindDataRecord(videoTicket, urlVideo, videoCall.ID));
                    listRecordSynchronized.Add(urlVideo);
                }
                if (!IsUrlFound)
                {
                    listRecordSynchronized.Add(string.Empty);
                }
            }

            if (listRecordSynchronized.Count == rowData.VideoCallLog.Count)
            {
                return true;
            }
            return false;
        }

        private static bool StringeeSyncImage(Row rowData, StringeeTicketQuery videoTicket)
        {
            int totalCountImages = 0;
			
            if (FunctionBase.IsNullOrWhiteSpace(rowData.Note) || rowData.Note.StartsWith("{") == false)
            {
                return true;
            }

            Note note = JsonConvert.DeserializeObject<Note>(rowData.Note);
            if (note == null)
            {
                return true;
            }
            if (note.Images == null)
            {
                return true;
            }

            List<string> listImageSynchronized = new List<string>();

            if (note.Images.Portrait != null)
            {
                if (FunctionBase.IsNullOrWhiteSpace(note.Images.Portrait.FileID) == false)
                {
                    totalCountImages++;
                    string imageID = note.Images.Portrait.FileID;
                    string requestID = Guid.NewGuid().ToString("N");
                    string pathFile =
                        $"{videoTicket.ApplicationNumber}_{videoTicket.TicketID}_{videoTicket.TicketUniqueID}_{imageID}.png";
                    string urlImage = new StringeeService(requestID).GetS3URL("", imageID, pathFile, out _);

                    if (FunctionBase.IsNullOrWhiteSpace(urlImage) == false)
                    {
                        StringeeContext.SaveImageTicket(StringeeBindDataImage(videoTicket, urlImage, imageID));
                        listImageSynchronized.Add(urlImage);
                    }
                }
            }

            if (note.Images.IDCardBack != null)
            {
                if (FunctionBase.IsNullOrWhiteSpace(note.Images.IDCardBack.FileID) == false)
                {
                    totalCountImages++;
                    string imageID = note.Images.IDCardBack.FileID;
                    string requestID = Guid.NewGuid().ToString("N");
                    string pathFile =
                        $"{videoTicket.ApplicationNumber}_{videoTicket.TicketID}_{videoTicket.TicketUniqueID}_{imageID}.png";
                    string urlImage = new StringeeService(requestID).GetS3URL("", imageID, pathFile, out _);

                    if (FunctionBase.IsNullOrWhiteSpace(urlImage) == false)
                    {
                        StringeeContext.SaveImageTicket(StringeeBindDataImage(videoTicket, urlImage, imageID));
                        listImageSynchronized.Add(urlImage);
                    }
                }
            }

            if (note.Images.IDCardFront != null)
            {
                if (FunctionBase.IsNullOrWhiteSpace(note.Images.IDCardFront.FileID) == false)
                {
                    totalCountImages++;
                    string imageID = note.Images.IDCardFront.FileID;
                    string requestID = Guid.NewGuid().ToString("N");
                    string pathFile =
                        $"{videoTicket.ApplicationNumber}_{videoTicket.TicketID}_{videoTicket.TicketUniqueID}_{imageID}.png";
                    string urlImage = new StringeeService(requestID).GetS3URL("", imageID, pathFile, out _);

                    if (FunctionBase.IsNullOrWhiteSpace(urlImage) == false)
                    {
                        StringeeContext.SaveImageTicket(StringeeBindDataImage(videoTicket, urlImage, imageID));
                        listImageSynchronized.Add(urlImage);
                    }
                }
            }

            if (listImageSynchronized.Count == totalCountImages)
            {
                return true;
            }
            return false;
        }

        public static StringeeRecordTicketData StringeeBindDataRecord(StringeeTicketQuery videoData, string url, string videoCallLogID)
        {
            StringeeRecordTicketData recordData = new StringeeRecordTicketData();
            recordData.TicketUniqueID = videoData.TicketUniqueID;
            recordData.ApplicationNumber = videoData.ApplicationNumber;
            recordData.TicketID = videoData.TicketID;
            recordData.VideoLink = url;
            recordData.VideoCallLogID = videoCallLogID;

            return recordData;
        }

        public static StringeeImageTicketData StringeeBindDataImage(StringeeTicketQuery videoData, string url, string fileID)
        {
            StringeeImageTicketData imageData = new StringeeImageTicketData();
            imageData.TicketUniqueID = videoData.TicketUniqueID;
            imageData.ApplicationNumber = videoData.ApplicationNumber;
            imageData.TicketID = videoData.TicketID;
            imageData.ImageLink = url;
            imageData.FileID = fileID;

            return imageData;
        }

        public static ScheduleData GetScheduleByName(string scheduleName)
        {
            ScheduleData schedule = ScheduleContext.GetScheduleByName(scheduleName);
            if (schedule == null)
            {
                LogController.LogInfo($"Can not read setting for Schedule:{scheduleName}");
                return null;
            }

            int currentHour = DateTime.Now.Hour;
            if (currentHour < schedule.TimeStart ||
                currentHour > schedule.TimeEnd)
            {
                return null;
            }

            if (schedule.IsDisable)
            {
                LogController.LogInfo($"{scheduleName} is disabled.");
                return null;
            }

            return schedule;
        }

        public static bool UpdateScheduleStatus(ScheduleData schedule)
        {
            return ScheduleContext.UpdateScheduleStatus(schedule);
        }

        private static void SyncApplication(List<long> listApplications)
        {
            try
            {
                List<F1ApplicationData> result = ApplicationBusiness.GetSyncData(listApplications);

                if (result.Count == 0)
                {
                    return;
                }

                if (result.Count > 0)
                {
                    ApplicationBusiness.SyncData(result);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreSyncApplication.Release();
            }
        }

        private static void SyncNotification(List<NotificationData> listNotifications)
        {
            try
            {
                if (IsEnableAdjust)
                {
                    listNotifications.ForEach(p =>
                    {
                        if (p != null && p.Username != null && p.DebitCredit.Equals("D"))
                        {
                            AdvertisingData advertisingData = UserAccountContext.GetAdvertising(p.Username);
                            if (advertisingData != null)
                            {
                                string response = new AdjustService().SendTransaction(advertisingData.Username, advertisingData.AdjustADID, advertisingData.GoogleADID, advertisingData.AppleADID, advertisingData.AppleADIDBackup);
                                if (response.Contains("OK"))
                                {
                                    LogController.LogInfo(p.Username + "-" + advertisingData.AdjustADID + "Debit: OK");
                                }
                                else
                                {
                                    LogController.LogInfo(p.Username + "-" + advertisingData.AdjustADID + "Debit: Error");
                                }
                            }
                        }
                    });
                }

                NotificationContext.InsertNotification(listNotifications);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreSyncNotification.Release();
            }
        }

        private static void SyncPaymentNotification(List<NotificationData> listNotifications)
        {
            try
            {
                NotificationContext.InsertNotification(listNotifications);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreSyncPaymentNotification.Release();
            }
        }

        private static void SyncActivation(List<string> listNotifications)
        {
            try
            {
                if (IsEnableAdjust)
                {
                    listNotifications.ForEach(p =>
                    {
                        AdvertisingData advertisingData = UserAccountContext.GetAdvertising(p);
                        if (advertisingData != null)
                        {
                            string response = new AdjustService().SendActivation(advertisingData.Username, advertisingData.AdjustADID, advertisingData.GoogleADID, advertisingData.AppleADID, advertisingData.AppleADIDBackup);
                            if (response.Contains("OK"))
                            {
                                LogController.LogInfo(p + "-" + advertisingData.AdjustADID + "Activation: OK");
                            }
                            else
                            {
                                LogController.LogInfo(p + "-" + advertisingData.AdjustADID + "Activation: Error");
                            }
                        }
                    });
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
            }
        }

        private static bool SyncInvoice()
        {
            List<NotificationReminderData> reminders = NotificationBusiness.GetInvoices();
            if (reminders.Count > 0)
            {
                NotificationBusiness.InsertReminders(reminders);
                return true;
            }
            return false;
        }


        private static void LogStart(string requestID, string scheduleName, string message)
        {
            Dictionary<string, string> content = new Dictionary<string, string>();
            content.Add("Message", message);

            RequestData request = new RequestData();
            request.RequestID = requestID;
            request.Function = scheduleName;
            request.RequestDateTime = FunctionBase.GetCurrentDateTime();
            request.Data = FunctionBase.Serialize(content);

            LogController.LogInfo(message);
            LogController.LogTrace(request);
        }

        private static void LogEnd(string requestID, string scheduleName, string message)
        {
            Dictionary<string, string> content = new Dictionary<string, string>();
            content.Add("Message", message);

            ResponseData response = new ResponseData();
            response.RequestID = requestID;
            response.Function = scheduleName;
            response.ResponseCode = ResponseEnum.Success;
            response.ResponseDateTime = FunctionBase.GetCurrentDateTime();
            response.Data = FunctionBase.Serialize(content);

            LogController.LogInfo(message);
            LogController.LogTrace(response);
        }

        private static bool SyncReminder(string excDays)
        {
            List<DebtReminderData> reminders = NotificationContext.GetReminders();

            if (reminders != null && reminders.Count > 0)
            {
                return InsertNotifications(reminders, excDays);
            }

            return false;
        }

        private static bool InsertNotifications(List<DebtReminderData> reminders, string excDays)
        {
            return NotificationContext.InsertReminderNotification(reminders, excDays);
        }

        private static void ProcessPostFeeSMS(object source, ElapsedEventArgs e)
        {
            TimerPostFeeSMS.Stop();

            try
            {
                string scheduleName = ScheduleEnum.PostFeeSMS;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                DateTime timeNow = DateTime.Now;
                if (dateTimeExecute.ToString(PatternEnum.Date) == timeNow.ToString(PatternEnum.Date))
                {
                    return;
                }

                //config of IsBatchFile
                PostFeeSMSBusiness.IsBatchFile = schedule.IsRewind;
                PostFeeSMSBusiness.TotalRecords = schedule.DateTimeRewind;
                if (PostFeeSMSBusiness.ProcessPostFeeSMS(schedule.RangeMinutes))
                {
                    // Update schedule data
                    schedule.DateTimeExecute = long.Parse(timeNow.ToString(PatternEnum.DateTime));
                    UpdateScheduleStatus(schedule);
                }      
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerPostFeeSMS.Start();
            }
        }

        private static void ProcessPostFeeCMF(object source, ElapsedEventArgs e)
        {
            TimerPostFeeCMF.Stop();

            try
            {
                string scheduleName = ScheduleEnum.PostFeeCMF;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                CMFPostFeeConfig config = GeneralContext.GetCMFConfig(ScheduleEnum.PostFeeCMF);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                DateTime timeNow = DateTime.Now;
                if (dateTimeExecute.ToString(PatternEnum.Date) == timeNow.ToString(PatternEnum.Date))
                {
                    return;
                }

                //config of IsBatchFile
                PostFeeCMFBusiness.IsBatchFile = schedule.IsRewind;
                PostFeeCMFBusiness.TotalRecords = schedule.DateTimeRewind;
                PostFeeCMFBusiness.Percent = config.FeeValue;

                if (PostFeeCMFBusiness.ProcessPostFeeCMF(schedule.RangeMinutes))
                {
                    // Update schedule data
                    schedule.DateTimeExecute = long.Parse(timeNow.ToString(PatternEnum.DateTime));
                    UpdateScheduleStatus(schedule);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerPostFeeCMF.Start();
            }
        }

        private static void ProcessPostFeeCMFLoyalty(object source, ElapsedEventArgs e)
        {
            TimerPostFeeCMF.Stop();

            try
            {
                string scheduleName = ScheduleEnum.PostFeeCMFLoyalty;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                CMFPostFeeConfig config = GeneralContext.GetCMFConfig(ScheduleEnum.PostFeeCMFLoyalty);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                DateTime timeNow = DateTime.Now;
                if (dateTimeExecute.ToString(PatternEnum.Date) == timeNow.ToString(PatternEnum.Date))
                {
                    return;
                }

                //config of IsBatchFile
                PostFeeCMFLoyaltyBusiness.IsBatchFile = schedule.IsRewind;
                PostFeeCMFLoyaltyBusiness.TotalRecords = schedule.DateTimeRewind;
                PostFeeCMFLoyaltyBusiness.Percent = config.FeeValue;

                if (PostFeeCMFLoyaltyBusiness.ProcessPostFeeCMFLoyalty(schedule.RangeMinutes))
                {
                    // Update schedule data
                    schedule.DateTimeExecute = long.Parse(timeNow.ToString(PatternEnum.DateTime));
                    UpdateScheduleStatus(schedule);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerPostFeeCMF.Start();
            }
        }

        private static void ProcessOnAccountChange(object source, ElapsedEventArgs e)
        {
            TimerSyncAccountChange.Stop();

            try
            {
                string scheduleName = ScheduleEnum.AccountChange;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                if (dateTimeExecute.ToString(PatternEnum.Date) == DateTime.Now.ToString(PatternEnum.Date))
                {
                    return;
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");

                TiktokBusiness.BatchSizeGet = (int)schedule.DateTimeRewind;
                NotificationBusiness.BatchSizeImport = schedule.RangeMinutes;

                if (SyncAccountChange())
                {
                    // Update schedule data
                    schedule.DateTimeExecute = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                    UpdateScheduleStatus(schedule);
                }

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerSyncAccountChange.Start();
            }
        }

        private static bool SyncAccountChange()
        {
            if (NotificationContext.CheckEOD() == false)
            {
                return false;
            }

            byte rant = 1;
            bool allOK = true;

            while (true)
            {
                List<AccountChangeData> accountChangDatas = NotificationBusiness.GetAccountChange(rant);

                if (accountChangDatas == null || accountChangDatas.Count == 0)
                    break;

                allOK &= NotificationBusiness.InsertAccountChanges(accountChangDatas);

                rant++;
            }

            return allOK;
        }

        private static void ProcessPostFeeTTS(object source, ElapsedEventArgs e)
        {
            TimerPostFeeTTS.Stop();

            try
            {
                string scheduleName = ScheduleEnum.PostFeeTTS;
                ScheduleData schedule = GetScheduleByName(scheduleName);
                if (schedule == null)
                {
                    return;
                }

                DateTime dateTimeExecute = FunctionBase.GetDate(schedule.DateTimeExecute.ToString());
                if (schedule.RangeDays != DateTime.Now.Day)
                {
                    return;
                }
                if (dateTimeExecute.ToString(PatternEnum.Date) == DateTime.Now.ToString(PatternEnum.Date))
                {
                    return;
                }

                // Start Schedule
                string requestID = FunctionBase.GetGUID();
                LogStart(requestID, scheduleName, $"Begin Schedule for {scheduleName}");

                PostFeeTTSBusiness.QuantityImport = schedule.RangeMinutes;
                PostFeeTTSBusiness.QuantityBatchFile = schedule.DateTimeRewind;

                bool ok;
                string nextParam;
                if (FunctionBase.IsNullOrWhiteSpace(schedule.ListParam))
                    ok = PostFeeTTSBusiness.SyncFeeTTS(requestID, out nextParam);
                else
                    ok = PostFeeTTSBusiness.SyncFeeTTS(requestID, schedule.ListParam, out nextParam);

                schedule.ListParam = ok ? string.Empty : nextParam;
                if (ok)
                    schedule.DateTimeExecute = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                UpdateScheduleStatus(schedule);

                LogEnd(requestID, scheduleName, $"End Schedule for {scheduleName}");
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerPostFeeTTS.Start();
            }
        }
    }
}
