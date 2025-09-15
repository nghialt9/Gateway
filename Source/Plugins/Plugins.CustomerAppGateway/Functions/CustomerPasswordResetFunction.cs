using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public sealed class CustomerPasswordResetFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(PluginFieldEnum.UserName);
            string password = GetFieldValue(PluginFieldEnum.Password);

            if (UserAccountBusiness.ResetPassword(
                Request.RawRequestID,
                userName,
                password,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}