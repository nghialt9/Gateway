using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ScheduleGateway.Business
{
    public static class NotificationBusiness
    {
        private static readonly string ReminderTitle;
        private static readonly string ReminderBody01;
        private static readonly string ReminderBody03;
        private static readonly string ReminderBody05;
        public static int BatchSizeImport;
        private static NotiNewAppConfigData _notiNewAppConfigData;

        static NotificationBusiness()
        {
            ReminderTitle = PluginSetting.Get(PluginSettingEnum.TemplateReminderTitle);
            ReminderBody01 = PluginSetting.Get(PluginSettingEnum.TemplateReminderText01);
            ReminderBody03 = PluginSetting.Get(PluginSettingEnum.TemplateReminderText03);
            ReminderBody05 = PluginSetting.Get(PluginSettingEnum.TemplateReminderText05);
        }


        public static List<NotificationData> GetSMSMessage(DateTime dateFrom, DateTime dateTo)
        {
            return NotificationContext.GetSMSMessage(dateFrom, dateTo);
        }
        public static List<NotificationData> GetSMSPaymentMessage(DateTime dateFrom, DateTime dateTo)
        {
            return NotificationContext.GetSMSPaymentMessage(dateFrom, dateTo);
        }

        public static List<string> GetActivationMessage(DateTime dateFrom, DateTime dateTo)
        {
            return NotificationContext.GetActivationMessage(dateFrom, dateTo);
        }

        public static List<AccountChangeData> GetAccountChange()
        {
            if (NotificationContext.CheckEOD())
            {
                return NotificationContext.GetAccountChange();
            }

            return new List<AccountChangeData>();
        }

        public static List<NotificationReminderData> GetInvoices()
        {
            if (NotificationContext.CheckEOD())
            {
                return NotificationContext.GetInvoices();
            }
            return new List<NotificationReminderData>();
        }

        public static bool InsertAccountChanges(List<AccountChangeData> accountChangDatas)
        {
            //method 1
            return PaymentContext.BulkInsertAccountChange(accountChangDatas, BatchSizeImport);
            //method 2
            //return PaymentContext.InsertAccountChangesInBatch(accountChangDatas);
        }

        public static bool InsertReminders(List<NotificationReminderData> listNotifications)
        {
            return NotificationContext.InsertReminderNotification(listNotifications, PluginFieldEnum.SMS_INVOICE);
        }

        public static bool SendNotification(
            string requestID,
            InAppNotificationData notification, int priority, string type = "1")
        {
            if (priority != 0)
            {
                Thread.Sleep(priority * 100);
            }

            ProcessContent(notification);

            Dictionary<string, object> content = new Dictionary<string, object>();
            string shortMessage = string.IsNullOrWhiteSpace(notification.Title)
                ? "VietCredit xin thông báo"
                : notification.Title;
            if (FunctionBase.IsInArray(notification.MessageType, MessageTypeEnum.Invoice, MessageTypeEnum.InvoicePd))
            {
                Dictionary<string, object> payload = new Dictionary<string, object>();
                payload.Add("navigationType", "screenName");
                payload.Add("value", "PaymentManagerScreen");
                content.Add("Payload", FunctionBase.Serialize(payload));
            }

            content.Add("PhoneNumber", notification.To);
            content.Add("Content", notification.Content);
            content.Add("ShortMessage", shortMessage);
            content.Add("Type", type);
            content.Add("ProductType", "1");

            return SendNotification(requestID, content);
        }

        private static void ProcessContent(InAppNotificationData notification)
        {
            _notiNewAppConfigData = CacheBase.Receive<NotiNewAppConfigData>(Enum.ConnectionEnum.NotiNewAppConfig);
            if (_notiNewAppConfigData == null)
            {
                return;
            }

            string content = notification.Content;
            string messageType = notification.MessageType.Trim();
            string pattern;
            Match match;
            switch (messageType)
            {
                case MessageTypeEnum.Payment:
                    //Template Content: "15/04 10:10 Cám ơn bạn đã thanh toán 500,000VND. Hạn mức còn lại 2,000,000VND. LH 19006515";
                    pattern = _notiNewAppConfigData.Payment.Pattern;
                    match = Regex.Match(content, pattern);
                    notification.Title = "Thông báo thanh toán dư nợ thẻ";

                    if (match.Success)
                    {
                        string repaymentAmount = match.Groups[1].Value; // 500,000 paidAmount
                        string cardAvailableLimit = match.Groups[2].Value; // 2,000,000 remainingLimit
                        notification.Content =
                            _notiNewAppConfigData.Payment.Content
                                .Replace("@RepaymentAmount", repaymentAmount)
                                .Replace("@CardAvailableLimit", cardAvailableLimit)
                                .Replace("@AccountNumber", notification.AccountNumber);
                    }

                    break;
                case MessageTypeEnum.Withdraw:
                    //Trân trọng thông báo 10/04 20:29:20 VietCredit đã giải ngân cho Quý khách 2,000,000 VND qua ATM Để được hỗ trợ gọi 19006515
                    pattern = _notiNewAppConfigData.Withdraw.Pattern;
                    match = Regex.Match(content, pattern);
                    notification.Title = "Thông báo phát sinh giao dịch";

                    if (match.Success)
                    {
                        string transactionAmount = match.Groups[1].Value; // 2,000,000
                        notification.Content =
                            _notiNewAppConfigData.Withdraw.Content
                                .Replace("@TransactionAmount", transactionAmount)
                                .Replace("@AccountNumber", notification.AccountNumber);
                    }

                    break;
                case MessageTypeEnum.Purchase:
                    //Trân trọng thông báo 08/04 07:04:00 Quý khách đã thực hiện giao dịch 2,000,000 VND Dư nơ hiện tại 1,066,604 VND Hạn mức còn lại 9,959,773 VND Để được hỗ trợ gọi 19006515
                    pattern = _notiNewAppConfigData.Purchase.Pattern;
                    match = Regex.Match(content, pattern);
                    notification.Title = "Thông báo phát sinh giao dịch";

                    if (match.Success)
                    {
                        string transactionAmount = match.Groups[1].Value; // 2,000,000
                        string cardAvailableLimit = match.Groups[2].Value; // 9,959,773
                        notification.Content =
                            _notiNewAppConfigData.Purchase.Content
                                .Replace("@TransactionAmount", transactionAmount)
                                .Replace("@CardAvailableLimit", cardAvailableLimit)
                                .Replace("@AccountNumber", notification.AccountNumber);
                    }
                    break;
                case MessageTypeEnum.Invoice:
                    //Template Content: "TK 30004159 co du no 5,732,245VND.QK vui long thanh toan tu 5,800,000VND truoc 15h ngay 07/12.LH 19006515";
                    pattern = _notiNewAppConfigData.Invoice.Pattern;
                    match = Regex.Match(content, pattern);
                    notification.Title = "Thông báo thanh toán dư nợ sao kê thẻ";

                    if (match.Success)
                    {
                        string accountNumber = match.Groups[1].Value; // 30004159
                        string totalAmountDue = match.Groups[2].Value; // 5,732,245
                        string minAmountDue = match.Groups[3].Value; // 5,800,000
                        string dueDate = match.Groups[4].Value; // 07/12

                        notification.Content =
                            _notiNewAppConfigData.Invoice.Content
                                .Replace("@AccountNumber", accountNumber)
                                .Replace("@TotalAmountDue", totalAmountDue)
                                .Replace("@InvoiceDate", DateTime.Now.ToString("dd/MM"))
                                .Replace("@MinAmountDue", minAmountDue)
                                .Replace("@DueDate", dueDate);
                    }

                    break;
            }
        }

        public static bool SendSMS(
            string requestID,
            SMSNotificationData notification, int priority)
        {
            if (priority != 0)
            {
                Thread.Sleep(priority * 100);
            }
            if (string.IsNullOrWhiteSpace(requestID))
            {
                requestID = FunctionBase.GetGUID();
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.SMSNotify;
            requestInfo.Data = FunctionBase.Serialize(notification);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool SendZNS(
            string requestID,
            ZNSNotificationData znsNotificationData)
        {
            if (string.IsNullOrWhiteSpace(requestID))
            {
                requestID = FunctionBase.GetGUID();
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.ZNSNotify;
            requestInfo.Data = FunctionBase.Serialize(znsNotificationData);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool SendNotification(string requestID, object content, bool isHistory = false)
        {
            if (string.IsNullOrWhiteSpace(requestID))
            {
                requestID = FunctionBase.GetGUID();
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.DopNotify;
            requestInfo.Data = FunctionBase.Serialize(content);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static List<SMSNotificationData> GetBalanceSMSNotifications(DateTime dateFrom)
        {
            return SendingNotificationContext.GetBalanceSMSNotifications(dateFrom);
        }

        public static List<SMSNotificationData> GetReminderNotifications(DateTime dateFrom)
        {
            return SendingNotificationContext.GetReminderNotifications(dateFrom);
        }

        public static List<SMSNotificationData> GetReminderSMSNotifications(DateTime dateFrom)
        {
            return SendingNotificationContext.GetReminderSMSNotifications(dateFrom);
        }
    }
}