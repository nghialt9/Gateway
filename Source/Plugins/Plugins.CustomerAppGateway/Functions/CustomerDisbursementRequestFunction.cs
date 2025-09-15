using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway
{
    public class CustomerDisbursementRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            if (customerProfile == null)
            {
                ResponseCode = ResponseEnum.Gone;
                return;
            }
            bool result = DisbursementBusiness.GetDisbursementRequest(
                RequestID,
                customerProfile.UserID,
                customerProfile.CIFNumber,
                out CustomerDisbursementResponseData disbursementResponse,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = disbursementResponse;

            }
            else
                ResponseCode = ResponseEnum.NotFound;
        }
    }
}
