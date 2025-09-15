using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public sealed class CustomerAccountConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(PluginFieldEnum.UserName);
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);

            if (UserAccountBusiness.ConfirmAccount(
                RequestID,
                Request.RawRequestID,
                userName,
                tokenCode,
                otpNumber,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}