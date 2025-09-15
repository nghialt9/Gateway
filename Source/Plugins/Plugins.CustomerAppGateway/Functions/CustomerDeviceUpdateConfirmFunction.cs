using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerDeviceUpdateConfirmFunction : MasterFunction
    {
        protected new DeviceUpdateRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != RequestContent.AccountNumber)
            {
                return;
            }

            bool result = UserAccountBusiness.ConfirmUpdateDevice(
                RequestID,
                Request.RawRequestID,
                RequestContent,
                out object responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}