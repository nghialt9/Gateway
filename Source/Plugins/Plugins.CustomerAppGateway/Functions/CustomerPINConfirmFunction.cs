using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerPINConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }

            if (CMSBusiness.ConfirmPIN(
                RequestID,
                Request.RawRequestID,
                accountNumber,
                tokenCode,
                otpNumber,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}