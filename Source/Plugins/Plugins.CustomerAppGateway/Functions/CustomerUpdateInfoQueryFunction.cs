using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateInfoQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            bool result = CMSBusiness.CustomerUpdateInfoQuery(
                RequestID,
                customerProfile.CIFNumber,
                out CustomerUpdateInfoQueryData customerInfo,
                out Description);
            if (result)
            {
                Content = customerInfo;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}