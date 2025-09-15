using System;
using System.Collections.Generic;
using System.Threading;
using System.Timers;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using Timer = System.Timers.Timer;

namespace Plugins.CustomerAppGateway.Business
{
    public static class ScheduleBusiness
    {
        /*
        internal static readonly Timer TimerNotification;
        private static readonly Semaphore SemaphoreNotification;

        static ScheduleBusiness()
        {
            int threads = PluginSetting.Get<int>(PluginSettingEnum.ScheduleThreads);
            threads = Math.Min(threads, 10);
            SemaphoreNotification = new Semaphore(threads, threads, FunctionBase.GetGUID());

            int interval = PluginSetting.Get<int>(PluginSettingEnum.ScheduleInterval);
            TimerNotification = new Timer(UnitEnum.Minute * interval);
            TimerNotification.Elapsed += ProcessOnNotification;
            TimerNotification.AutoReset = true;
            TimerNotification.Start();
        }
        */
        public static void Initialize()
        {
        }
        /*
        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void ProcessOnNotification(object source, ElapsedEventArgs e)
        {
            TimerNotification.Stop();

            try
            {
                if (IsSkipHour())
                {
                    return;
                }

                DateTime dateFrom = DateTime.Now.AddDays(-3);
                List<InAppNotificationData> messages = NotificationBusiness.GetBalanceNotifications(dateFrom);
                while (messages.Count > 0)
                {
                    foreach (InAppNotificationData message in messages)
                    {
                        Thread thread = SpawnThread(
                            SemaphoreNotification,
                            () =>
                            {
                                SendNotification(message);
                            });
                        thread.Start();
                    }

                    messages = NotificationBusiness.GetBalanceNotifications(dateFrom);
                }

                // Notification for Payment Reminder
                dateFrom = DateTime.Now;
                messages = NotificationBusiness.GetReminderNotifications(dateFrom);
                while (messages.Count > 0)
                {
                    foreach (InAppNotificationData message in messages)
                    {
                        Thread thread = SpawnThread(
                            SemaphoreNotification,
                            () =>
                            {
                                SendNotification(message);
                            });
                        thread.Start();
                    }

                    messages = NotificationBusiness.GetReminderNotifications(dateFrom);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerNotification.Start();
            }
        }

        private static void SendNotification(InAppNotificationData notification)
        {
            try
            {
                string requestID = FunctionBase.GetGUID();
                NotificationBusiness.SendNotification(requestID, notification);
                LogController.LogTrace(requestID, "Task finished.", ContentEnum.Text, true);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreNotification.Release();
            }
        }

        private static bool IsSkipHour()
        {
            List<int> listSkipHours = new List<int>
            {
                0, 1, 2, 3, 4, 5, 6, 22, 23
            };

            return listSkipHours.Contains(DateTime.Now.Hour);
        }
        */
    }
}