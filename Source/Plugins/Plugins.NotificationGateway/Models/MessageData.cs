using Plugins.NotificationGateway.Enums;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Models
{
    public class MessageData
    {
        public string RawRequestID { get; set; }
        public string RequestID { get; set; }
        public string MessageType { get; set; }
        public string NotificationType { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public AppNotificationData Notification { get; set; }
        public EmailRequestData Email { get; set; }
        public VnpayRequestData Vnpay { get; set; }
        public ZnsRequestData Zns { get; set; }

        public MessageLogData ToMessageLog()
        {
            string messageType = MessageType;
            if (string.IsNullOrWhiteSpace(messageType))
            {
                messageType = MessageTypeEnum.Notification;
            }

            MessageLogData log = new MessageLogData();
            log.RequestID = RequestID;
            log.MessageType = messageType;
            log.NotificationType = NotificationType;
            log.IsEncrypt = messageType == MessageTypeEnum.OneTimePassword;
            log.MessageStatus = MessageStatusEnum.Finished;
            log.DateTimeCreate = FunctionBase.GetDateTimeModify();

            switch (NotificationType)
            {
                case NotificationTypeEnum.SMS:
                    log.From = From + string.Empty;
                    log.To = To;
                    log.Title = Title + string.Empty;
                    log.Content = Content;
                    break;

                case NotificationTypeEnum.ZNS:
                    log.From = From + string.Empty;
                    log.To = To;
                    log.Title = Title + string.Empty;
                    log.Content = Content;
                    break;

                case NotificationTypeEnum.Email:
                    log.From = Email.From + string.Empty;
                    log.To = Email.To + string.Empty;
                    log.Title = Email.Title + string.Empty;
                    log.Content = Email.Content;
                    break;

                default:
                    log.To = Notification.To;
                    log.Content = Notification.Content;
                    break;
            }

            return log;
        }
    }
}