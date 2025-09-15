using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.EContractGateway.Business
{
    public static class NotificationBusiness
    {
        public static bool SendNotification(
            string requestID,
            string phoneNumber, 
            string content)
        {
            NotificationData notification = new NotificationData();
            notification.MessageType = "Notification";
            notification.To = phoneNumber;
            notification.Content = content;

            RequestData request = new RequestData();
            request.RequestID = requestID;
            request.Function = FunctionAPIEnum.SmsNotify;
            request.Data = FunctionBase.Serialize(notification);

            ResponseData responseInfo = CoreBusiness.Execute(request);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}