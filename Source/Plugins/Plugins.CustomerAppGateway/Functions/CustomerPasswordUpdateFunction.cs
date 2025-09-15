using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public sealed class CustomerPasswordUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(PluginFieldEnum.UserName);
            string passwordOld = GetFieldValue(PluginFieldEnum.PasswordOld);
            string passwordNew = GetFieldValue(PluginFieldEnum.Password);

            if (passwordOld == passwordNew)
            {
                Description = "Password invalid";
                return;
            }

            if (UserAccountBusiness.UpdatePassword(
                Request.RawRequestID,
                userName,
                passwordOld,
                passwordNew,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}