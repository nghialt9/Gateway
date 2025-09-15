using Plugins.ESBGateway.Business;
using Plugins.ESBGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ESBGateway.Functions
{
    public class ESBNotificationPushFunction : MasterFunction
    {
        protected new NotificationRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.PhoneNumber,
                    RequestContent.Content))
            {
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = ESBBusiness.SendNotification(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}