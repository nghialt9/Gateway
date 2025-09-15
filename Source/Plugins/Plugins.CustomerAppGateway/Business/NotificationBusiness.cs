using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class NotificationBusiness
    {
        private static readonly string NotificationTopic = PluginSetting.Get(PluginSettingEnum.NotificationTopic);
        private static readonly Semaphore SemaphoreNotification = new Semaphore(10, 10, FunctionBase.GetGUID());

        public static object Search(NotificationSearchData searchData)
        {
            if (searchData.PageIndex < 0)
            {
                searchData.PageIndex = 0;
            }

            if (searchData.PageCount <= 0 ||
                searchData.PageCount >= 50)
            {
                searchData.PageCount = 10;
            }

            List<NotificationData> notifications =
                NotificationContext.Search(
                    searchData, 
                    out int totalUnread,
                    out int totalUnreadPromotions,
                    out int totalUnreadNews,
                    out int totalUnreadNotifications)
                ?? new List<NotificationData>();

            List<NotificationData> listFeaturePromotions = notifications
                .Where(item => 
                    item.NotificationType == NotificationTypeEnum.Promotion &&
                    item.IsFeature)
                .OrderByDescending(item => item.DateCreate)
                .ToList();

            List<NotificationData> listPromotions = notifications
                .Where(item => 
                    item.NotificationType == NotificationTypeEnum.Promotion &&
                    item.IsFeature == false)
                .OrderByDescending(item => item.DateCreate)
                .ToList();

            List<NotificationData> listFeatureNews = notifications
                .Where(item =>
                    item.NotificationType == NotificationTypeEnum.Notification &&
                    item.IsFeature)
                .OrderByDescending(item => item.DateCreate)
                .ToList();

            List<NotificationData> listNews = notifications
                .Where(item =>
                    item.NotificationType == NotificationTypeEnum.Notification &&
                    item.IsFeature == false)
                .OrderByDescending(item => item.DateCreate)
                .ToList();

            List<NotificationData> listNotifications = notifications
                .Where(item => item.NotificationType == NotificationTypeEnum.AppNotification)
                .OrderByDescending(item => item.DateCreate)
                .ToList();

            Dictionary<string, object> mapPromotions = new Dictionary<string, object>();
            mapPromotions.Add("Features", listFeaturePromotions);
            mapPromotions.Add("Items", listPromotions);
            mapPromotions.Add("TotalUnread", totalUnreadPromotions);

            Dictionary<string, object> mapNews = new Dictionary<string, object>();
            mapNews.Add("Features", listFeatureNews);
            mapNews.Add("Items", listNews);
            mapNews.Add("TotalUnread", totalUnreadNews);

            Dictionary<string, object> mapNotifications = new Dictionary<string, object>();
            mapNotifications.Add("Items", listNotifications);
            mapNotifications.Add("TotalUnread", totalUnreadNotifications);

            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("Promotions", mapPromotions);
            result.Add("Notifications", mapNews);
            result.Add("AppNotifications", mapNotifications);
            result.Add("TotalUnread", totalUnread);

            return result;
        }

        public static List<NotificationData> QueryList(NotificationListData queryData)
        {
            if (queryData.PageIndex < 0)
            {
                queryData.PageIndex = 0;
            }

            if (queryData.PageCount <= 0 ||
                queryData.PageCount >= 50)
            {
                queryData.PageCount = 10;
            }

            return NotificationContext.QueryList(queryData);
        }

        public static NotificationData QueryByID(NotificationQueryData queryData)
        {
            return NotificationContext.QueryByID(queryData);
        }

        public static bool InsertNotifications(string requestID, NotificationInsertData notification)
        {
            if (notification.NotificationID == 0)
            {
                AppNotificationData appNotification = new AppNotificationData();
                appNotification.Title = notification.NotificationTitle;
                appNotification.Content = notification.FullContent;
                appNotification.ShortDescription = notification.ShortDescription;
                appNotification.CreatedBy = notification.UserIDCreate;
                appNotification.CreatedAt = notification.DateTimeCreate;
                    
                if (NotificationContext.InsertAppNotification(appNotification) == false)
                {
                    return false;
                }

                notification.NotificationID = appNotification.Id;
                notification.NotificationType = NotificationTypeEnum.AppNotification;
            }

            bool result = NotificationContext.InsertNotifications(notification);
            if (result)
            {
                SendNotification(requestID, notification);
            }

            return result;
        }

        public static int GetTotalUnread(int userID)
        {
            return NotificationContext.GetTotalUnread(userID);
        }

        public static List<FlashSaleData> GetFlashSales()
        {
            return NotificationContext.GetFlashSales();
        }

        public static List<InAppNotificationData> GetBalanceNotifications(DateTime dateFrom)
        {
            return NotificationContext.GetBalanceNotifications(dateFrom);
        }

        public static List<InAppNotificationData> GetReminderNotifications(DateTime dateFrom)
        {
            return NotificationContext.GetReminderNotifications(dateFrom);
        }

        public static List<SMSNotificationData> GetSMSNotifications(
            string cifNumber,
            int pageIndex,
            int pageCount)
        {
            // Set default param
            if (pageIndex < 0)
            {
                pageIndex = 0;
            }

            if (pageCount <= 0 ||
                pageCount >= 50)
            {
                pageCount = 10;
            }

            return NotificationContext.GetSMSNotifications(cifNumber, pageIndex, pageCount);
        }

        public static bool SendNotification(string requestID, NotificationRequestData request)
        {
            List<string> tokens = new List<string>();
            bool isHasDevice = string.IsNullOrWhiteSpace(request.DeviceID) == false;

            // Only send to specify device
            if (isHasDevice)
            {
                if (UserAccountBusiness.GetFirebaseToken(request.DeviceID, out string token))
                {
                    tokens.Add(token);
                }
            }
            // Send all devices of customer
            else
            {
                tokens = UserAccountBusiness.GetFirebaseTokens(new List<string> {request.PhoneNumber});
            }

            if (tokens.Count == 0)
            {
                return false;
            }

            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add("To", string.Join(",", tokens));
            content.Add("Title", request.Title);
            content.Add("Content", request.Content);
            content.Add("IsTopic", false);
            content.Add("Payload", request.Payload);

            return SendNotification(requestID, content);
        }

        public static bool SendNotification(
            string requestID, 
            InAppNotificationData notification)
        {
            string title = string.IsNullOrWhiteSpace(notification.Title)
                ? "VietCredit xin thông báo"
                : notification.Title;

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload.Add("NotificationID", 0);
            payload.Add("NotificationType", "Balance");

            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add("To", notification.Token);
            content.Add("Title", title);
            content.Add("Content", notification.Content);
            content.Add("IsTopic", false);
            content.Add("Payload", payload);

            return SendNotification(requestID, content);
        }

        private static bool SendNotification(string requestID, NotificationInsertData notification)
        {
            bool isTopic = notification.Receivers.Count == 0;

            NotificationPushData message = new NotificationPushData();
            message.IsTopic = isTopic;
            message.Title = notification.NotificationTitle;
            message.Content = notification.ShortDescription;
            message.Image = notification.NotificationImage;
            message.Payload = notification.Payload;

            if (message.Payload != null)
            {
                message.Payload.Add(nameof(notification.NotificationID), notification.NotificationID);
                message.Payload.Add(nameof(notification.NotificationType), notification.NotificationType);
            }

            if (isTopic)
            {
                message.To = NotificationTopic;
                SendNotification(requestID, message);
            }
            else
            {
                int page = 0;
                const int itemPerBatch = 10;
                HashSet<string> items = new HashSet<string>(notification.Receivers
                    .Skip(page * itemPerBatch)
                    .Take(itemPerBatch));

                while (items.Count > 0)
                {
                    List<string> listItems = items.ToList();
                    Thread thread = SpawnThread(() =>
                    {
                        SendNotification(requestID, listItems, message);
                    });
                    thread.Start();

                    // Next
                    page++;
                    items.Clear();
                    items = new HashSet<string>(notification.Receivers
                        .Skip(page * itemPerBatch)
                        .Take(itemPerBatch));
                }
            }

            return true;
        }

        private static bool SendNotification(string requestID, object content)
        {
            if (string.IsNullOrWhiteSpace(requestID))
            {
                requestID = FunctionBase.GetGUID();
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.AppNotify;
            requestInfo.Data = FunctionBase.Serialize(content);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }


        private static Thread SpawnThread(ThreadStart threadStart)
        {
            SemaphoreNotification.WaitOne();
            return new Thread(threadStart);
        }

        private static void SendNotification(
            string requestID,
            ICollection<string> items, 
            NotificationPushData message)
        {
            try
            {
                List<string> listTokens = UserAccountBusiness.GetFirebaseTokens(items);
                if (listTokens.Count == 0)
                {
                    return;
                }

                message.To = string.Join(",", listTokens);
                SendNotification(requestID, message);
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
    }
}