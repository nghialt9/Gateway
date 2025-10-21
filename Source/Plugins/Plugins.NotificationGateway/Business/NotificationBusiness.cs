using System.Collections.Generic;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Models.DOPCard;
using Plugins.NotificationGateway.Providers;

using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Models;
using Plugins.NotificationGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class NotificationBusiness
    {
        public static bool InsertLog(MessageLogData log)
        {
            return NotificationContext.InsertMessageLog(log);
        }

        public static bool Send(MessageData message)
        {
            bool result;
            switch (message.NotificationType)
            {
                case NotificationTypeEnum.SMS:
                    result = SmsBusiness.Send(message.To, message.Content, message.MessageType);
                    break;

                case NotificationTypeEnum.Notification:
                    result = FirebaseBusiness.Send(message.Notification);

                    // Skip database logging
                    return result;

                case NotificationTypeEnum.Email:
                    result = EmailBusiness.Send(message.Email, message.RawRequestID);
                    break;

                case NotificationTypeEnum.Vnpay:
                    result = ServiceBusiness.VnpaySend(message.Vnpay);
                    return result;

                case NotificationTypeEnum.ZNS:
                    result = ZnsBusiness.Send(message.Zns);
                    break;

                case NotificationTypeEnum.Dop:
                    result = ServiceBusiness.DopSend(message.Vnpay);
                    return result;

                default:
                    return false;
            }

            if (result)
            {
                TaskData logTask = new TaskData(
                    message.RequestID,
                    "Insert Log",
                    () =>
                    {
                        MessageLogData log = message.ToMessageLog();
                        InsertLog(log);
                    });

                TaskController.Enqueue(logTask);
            }

            return result;
        }

        public static List<MessageLogData> GetLog(FilterReq req)
        {
            List<MessageLogData> results = NotificationContext.GetMessageLog(req);
            foreach (var item in results)
            {
                if (item.MessageType == "OTP")
                {
                    item.Content = CryptographyBase.DecryptSymmetric((string)ApplicationSetting.MasterKey, item.Content);
                }
            }
            return results;
        }

        public static DopUpdateRenewStatusResponse UpdateRenewStatus(DopUpdateRenewStatusRequest renewStatusRequest)
        {
            return ServiceBusiness.DopUpdateStatus(renewStatusRequest);
        }

        public static DOPCardCallbackResponse DOPCardCallback(DOPCardCallbackRequest request)
        {
            return ServiceBusiness.DopCardCallback(request);
        }

        public static bool DOPTTCallback(string requestId, DOPTTCallbackRequest request)
        {
            return new DopTTService(requestId).Send(request.Data, request.Router);
        }
    }
}