using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateInfoConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);

            if (OTPBusiness.ConfirmOTP(
                RequestID,
                Request.RawRequestID,
                accountNumber,
                OTPActionEnum.CustomerUpdateInfo,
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