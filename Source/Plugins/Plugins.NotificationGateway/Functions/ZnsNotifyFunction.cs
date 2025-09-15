using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Services;
using ServiceGateway.Core.Functions;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Functions
{
    public class ZnsNotifyFunction : MasterFunction
    {
        protected new ZnsRequestData RequestContent;
        public override void Execute()
        {
            ZaloService._configData = CacheBase.Receive<PartnerConfigData>(PartnerConfigEnum.ZaloZNS);
            if (ZaloService._configData != null && ZaloService._configData.IsDisable)
            {
                ResponseCode = ResponseEnum.Locked;
                return;
            }

            if (IsPilotPhone(RequestContent.PhoneNumber) == false)
            {
                ResponseCode = ResponseEnum.NotImplemented;
                return;
            }

            if (FunctionBase.IsAllNullOrWhiteSpace(
                RequestContent.PhoneNumber,
                RequestContent.TemplateType,
                RequestContent.AccountNumber))
            {
                return;
            }

            RequestContent.RequestId = RequestID;

            MessageData message = new MessageData();
            message.RequestID = RequestID;
            message.To = RequestContent.PhoneNumber;
            message.Content = RequestContent.Content;
            message.NotificationType = NotificationTypeEnum.ZNS;
            message.Zns = RequestContent;

            bool result = NotificationBusiness.Send(message);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }

        public static bool IsPilotPhone(string phoneNumber)
        {
            string value = FunctionBase.FormatPhoneNumber(phoneNumber);
            return FunctionBase.IsNullOrWhiteSpace(ZaloService._configData.PilotPhones) ||
                   ZaloService._configData.PilotPhones.Contains(value);
        }
    }
}