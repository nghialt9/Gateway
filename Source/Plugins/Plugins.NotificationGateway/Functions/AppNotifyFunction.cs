using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Functions
{
    public class AppNotifyFunction : MasterFunction
    {
        protected new AppNotificationData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            MessageData message = new MessageData();
            message.RequestID = RequestID;
            message.NotificationType = NotificationTypeEnum.Notification;
            message.Notification = RequestContent;

            bool result = NotificationBusiness.Send(message);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}