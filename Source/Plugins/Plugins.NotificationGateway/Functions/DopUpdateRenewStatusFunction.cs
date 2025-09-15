using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Models;
using ServiceGateway.Core.Functions;

namespace Plugins.NotificationGateway.Functions
{
    public class DopUpdateRenewStatusFunction : MasterFunction
    {
        protected new DopUpdateRenewStatusRequest RequestContent;

        public override void Execute()
        {

            if (string.IsNullOrWhiteSpace(RequestContent.PhoneNumber) && string.IsNullOrWhiteSpace(RequestContent.CIFNumber))
            {
                Description = "PhoneNumber or CIFNumber is required";
                return;
            }

            if (string.IsNullOrWhiteSpace(RequestContent.RequestID))
            {
                Description = "RequestID is required";
                return;
            }

            if (string.IsNullOrWhiteSpace(RequestContent.Status))
            {
                Description = "Status is required";
                return;
            }

            DopUpdateRenewStatusResponse result = NotificationBusiness.UpdateRenewStatus(RequestContent);
            Description = result.ResponseMessage;
            Content = result.Data;
            ResponseCode = result.ResponseCode;
        }
    }
}
