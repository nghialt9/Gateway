using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerApplicationResetFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            string IsChangeDevice = GetFieldValue("IsChangeDevice");


            bool result = ApplicationBusiness.Reset(RequestID, customerProfile, IsChangeDevice);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}