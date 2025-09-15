using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Functions
{
    public class SmsNotifyFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.To);
            string content = GetFieldValue(PluginFieldEnum.Content);
            string messageType = GetFieldValue(PluginFieldEnum.MessageType);

            if (string.IsNullOrWhiteSpace(content))
            {
                return;
            }

            MessageData message = new MessageData();
            message.RequestID = RequestID;
            message.To = phoneNumber;
            message.Content = content;
            message.MessageType = messageType;
            message.NotificationType = NotificationTypeEnum.SMS;

            bool result = NotificationBusiness.Send(message);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}