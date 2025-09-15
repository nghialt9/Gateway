using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerPINResendFunction : MasterFunction
    {
        public override void Execute()
        {
            //string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            //CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            //if (customerProfile == null ||
            //    customerProfile.CIFNumber != cifNumber)
            //{
            //    return;
            //}

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            bool result = CMSBusiness.ResendPIN(RequestID, customerProfile.CIFNumber, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}