using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Functions
{
    public class EmailNotifyFunction : MasterFunction
    {
        protected new EmailRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            MessageData message = new MessageData();
            message.RequestID = RequestID;
            message.RawRequestID = Request.RawRequestID;
            message.NotificationType = NotificationTypeEnum.Email;
            message.Email = RequestContent;

            bool result = NotificationBusiness.Send(message);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}