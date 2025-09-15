using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using Timer = System.Timers.Timer;

namespace Plugins.ScheduleGateway.Business
{
    public static class SendingScheduleBusiness
    {
        internal static readonly Timer TimerBalanceNotification;
        internal static readonly Timer TimerReminderNotification;
        private static readonly Semaphore SemaphoreReminderNotification = new Semaphore(1, 5, FunctionBase.GetGUID());
        internal static readonly Timer TimerReminderSMSNotification;
        private static readonly Semaphore SemaphoreReminderSMSNotification = new Semaphore(1, 5, FunctionBase.GetGUID());

        static SendingScheduleBusiness()
        {
            TimerBalanceNotification = new Timer(UnitEnum.Minute * 1);
            TimerBalanceNotification.Elapsed += ProcessOnBalanceNotification;
            TimerBalanceNotification.AutoReset = true;
            TimerBalanceNotification.Start();
            TimerReminderNotification = new Timer(UnitEnum.Minute * 1);
            TimerReminderNotification.Elapsed += ProcessOnReminderNotification;
            TimerReminderNotification.AutoReset = true;
            TimerReminderNotification.Start();
            TimerReminderSMSNotification = new Timer(UnitEnum.Minute * 1);
            TimerReminderSMSNotification.Elapsed += ProcessOnReminderSMSNotification;
            TimerReminderSMSNotification.AutoReset = true;
            TimerReminderSMSNotification.Start();
        }

        public static void Initialize()
        {
        }

        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void ProcessOnBalanceNotification(object source, ElapsedEventArgs e)
        {
            TimerBalanceNotification.Stop();

            try
            {
                DateTime dateFrom = DateTime.Now.AddDays(-3);
                List<SMSNotificationData> smsMessages = NotificationBusiness.GetBalanceSMSNotifications(dateFrom);
                while (smsMessages.Count > 0)
                {
                    foreach (SMSNotificationData smsMessage in smsMessages)
                    {
                        if (FunctionBase.IsAllNullOrWhiteSpace(smsMessage.To) == false)
                        {
                            InAppNotificationData message = new InAppNotificationData
                            {
                                Content = smsMessage.Content,
                                To = smsMessage.To,
                                AccountNumber = smsMessage.AccountNumber,
                                MessageType = smsMessage.MessageType
                            };

                            string requestID = FunctionBase.GetGUID();
                            NotificationBusiness.SendNotification(requestID, message, 0, "2");
                        }

                        if (smsMessage.IsSMS.HasValue == false || smsMessage.IsSMS.Value)
                        {
                            smsMessage.Content = FunctionBase.RemoveUnicode(smsMessage.Content);
                            if (SendZNS(smsMessage, TemplateType.TemplatePayment) == false)
                            {
                                SendSMS(smsMessage, 2);
                            }
                        }
                    }

                    smsMessages = NotificationBusiness.GetBalanceSMSNotifications(dateFrom);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerBalanceNotification.Start();
            }
        }

        private static void ProcessOnReminderNotification(object source, ElapsedEventArgs e)
        {
            TimerReminderNotification.Stop();

            try
            {
                DateTime dateFrom = DateTime.Now;
                List<SMSNotificationData> appMessages = NotificationBusiness.GetReminderNotifications(dateFrom);
                while (appMessages.Count > 0)
                {
                    foreach (SMSNotificationData appMessage in appMessages)
                    {
                        Thread thread = SpawnThread(
                            SemaphoreReminderNotification,
                            () =>
                            {
                                SendSMSPDNotification(appMessage, SemaphoreReminderNotification, 1);
                            });
                        thread.Start();
                    }

                    appMessages = NotificationBusiness.GetReminderNotifications(dateFrom);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerReminderNotification.Start();
            }
        }

        private static void ProcessOnReminderSMSNotification(object source, ElapsedEventArgs e)
        {
            TimerReminderSMSNotification.Stop();

            try
            {
                DateTime dateFrom = DateTime.Now;
                List<SMSNotificationData> smsMessages = NotificationBusiness.GetReminderSMSNotifications(dateFrom);
                while (smsMessages.Count > 0)
                {
                    foreach (SMSNotificationData smsMessage in smsMessages)
                    {
                        Thread thread = SpawnThread(
                            SemaphoreReminderSMSNotification,
                            () =>
                            {
                                SendSMS(smsMessage, SemaphoreReminderSMSNotification, 1);
                            });
                        thread.Start();
                    }

                    smsMessages = NotificationBusiness.GetReminderSMSNotifications(dateFrom);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerReminderSMSNotification.Start();
            }
        }

        private static void SendSMSPDNotification(SMSNotificationData smsMessage, Semaphore semaphore, int priority = 0)
        {
            try
            {
                string type = smsMessage.IsRead.StartsWith("4_") ? TemplateType.TemplatePD13 : TemplateType.TemplatePD15;
                if (SendZNS(smsMessage, type) == false)
                {
                    if (SendSMS(smsMessage, priority) == false)
                    {
                        InAppNotificationData message = new InAppNotificationData
                        {
                            Content = smsMessage.Content,
                            To = smsMessage.To,
                            MessageType = MessageTypeEnum.InvoicePd
                        };

                        NotificationBusiness.SendNotification(FunctionBase.GetGUID(), message, 0, "2");
                    }
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                semaphore.Release();
            }
        }

        private static void SendSMS(SMSNotificationData notification, Semaphore semaphore, int priority = 0)
        {
            try
            {
                string requestID = FunctionBase.GetGUID();
                if (SendZNS(notification, TemplateType.TemplateInvoice) == false)
                {
                    NotificationBusiness.SendSMS(requestID, notification, priority);
                }

                if (FunctionBase.IsAllNullOrWhiteSpace(notification.To) == false)
                {
                    InAppNotificationData notify = new InAppNotificationData
                    {
                        Content = notification.Content,
                        To = notification.To,
                        AccountNumber = notification.AccountNumber,
                        MessageType = MessageTypeEnum.Invoice
                    };

                    NotificationBusiness.SendNotification(requestID, notify, priority);
                }

                LogController.LogTrace(requestID, "Task finished.", ContentEnum.Text, true);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                semaphore.Release();
            }
        }

        private static bool SendSMS(SMSNotificationData notification, int priority = 0)
        {
            try
            {
                return NotificationBusiness.SendSMS(FunctionBase.GetGUID(), notification, priority);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        private static bool SendZNS(SMSNotificationData notification, string templateType)
        {
            try
            {
                string requestID = FunctionBase.GetGUID();
                ZNSNotificationData znsNotificationData = new ZNSNotificationData
                {
                    RequestId = requestID,
                    Content = notification.Content,
                    TemplateType = templateType,
                    AccountNumber = notification.AccountNumber ?? notification.To,
                    PhoneNumber = notification.To,
                    FullName = notification.FullName ?? notification.To
                };
                string pattern = string.Empty;
                Match match;
                switch (templateType)
                {
                    case TemplateType.TemplatePayment:
                        //Template Content: "15/04 10:10 Cám ơn bạn đã thanh toán 500,000VND. Hạn mức còn lại 2,000,000VND. LH 19006515";
                        // Biểu thức chính quy để tìm các giá trị cần thiết
                        pattern = @"(\d{1,2}/\d{1,2} \d{1,2}:\d{1,2}).*?(\d{1,3}(?:[,.]\d{3})*|\d+)VND.*?(\d{1,3}(?:[,.]\d{3})*|\d+)VND";

                        match = Regex.Match(notification.Content, pattern);

                        if (match.Success)
                        {
                            znsNotificationData.Date = match.Groups[1].Value; // 15/04 10:10
                            znsNotificationData.MinAmount = match.Groups[2].Value; // 500,000 paidAmount
                            znsNotificationData.TotalAmount = match.Groups[3].Value; // 2,000,000 remainingLimit
                        }
                        else
                        {
                            return false;
                        }

                        break;

                    case TemplateType.TemplateInvoice:
                        //Template Content: "TK 30004159 co du no 5,732,245VND.QK vui long thanh toan tu 5,800,000VND truoc 15h ngay 07/12.LH 19006515";
                        // Biểu thức chính quy để tìm các giá trị cần thiết
                        pattern = @"TK (\d+).*?(\d{1,3}(?:[,.]\d{3})*|\d+)VND.*?(\d{1,3}(?:[,.]\d{3})*|\d+)VND.*?ngay (\d{1,2}/\d{1,2})";

                        match = Regex.Match(notification.Content, pattern);

                        if (match.Success)
                        {
                            znsNotificationData.AccountNumber = match.Groups[1].Value; // 30004159
                            znsNotificationData.TotalAmount = match.Groups[2].Value; // 5,732,245
                            znsNotificationData.MinAmount = match.Groups[3].Value; // 5,800,000
                            znsNotificationData.Date = match.Groups[4].Value; // 07/12
                        }
                        else
                        {
                            return false;
                        }

                        break;

                    case TemplateType.TemplatePD13:
                        //Template Content: "TK 123456788 da tre han.TT gap so tien tam tinh 3,000,000 VND tranh phat sinh phi khong TT so tien toi thieu lan2. Xac thuc CCCD truoc 1/1/2025.Bo qua neu da TT";
                        // Biểu thức chính quy để tìm các giá trị cần thiết
                        pattern = @"TK\s(\d+).*?tam tinh\s([\d,]+)\s*VND.*?lan\s*(\d+)";
                        match = Regex.Match(notification.Content, pattern, RegexOptions.Singleline);

                        if (match.Success)
                        {
                            znsNotificationData.AccountNumber = match.Groups[1].Value;   // "123456788"
                            znsNotificationData.TotalAmount = match.Groups[2].Value;         // "3000000"
                            znsNotificationData.MinAmount = "0";
                            znsNotificationData.Day = match.Groups[3].Value;             // "2"
                        }
                        else
                        {
                            return false;
                        }

                        break;

                    case TemplateType.TemplatePD15:
                        //TK 30009598 tre han 4 ngay. TT gap So tien toi thieu tam tinh 700,000 VND, tranh anh huong lich su tin dung. Xac thuc CCCD truoc 1/1/2025. Bo qua neu da TT";
                        // Biểu thức chính quy để tìm các giá trị cần thiết
                        pattern = @"TK\s(\d+).*?tre han\s(\d+)\s+ngay.*?tam tinh\s([\d,.]+)\s*VND";

                        match = Regex.Match(notification.Content, pattern, RegexOptions.Singleline);

                        if (match.Success)
                        {
                            znsNotificationData.AccountNumber = match.Groups[1].Value;   // "123456786"
                            znsNotificationData.Day = match.Groups[2].Value;         // "20"
                            znsNotificationData.TotalAmount = match.Groups[3].Value;         // "3000000"
                            znsNotificationData.MinAmount = "0";
                        }
                        else
                        {
                            return false;
                        }

                        break;
                }

                return NotificationBusiness.SendZNS(requestID, znsNotificationData);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }
    }
}