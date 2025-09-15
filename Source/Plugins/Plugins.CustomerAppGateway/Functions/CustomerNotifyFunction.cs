using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class CustomerNotifyFunction : MasterFunction
    {
        protected new NotificationRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(RequestContent.CIFNumber) &&
                string.IsNullOrWhiteSpace(RequestContent.PhoneNumber))
            {
                LogController.LogTrace(RequestID, "CIFNumber or PhoneNumber is required.");
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = UserAccountBusiness.SendNotification(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}