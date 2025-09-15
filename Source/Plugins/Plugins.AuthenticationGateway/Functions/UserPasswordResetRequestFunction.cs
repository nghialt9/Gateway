using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;

using ServiceGateway.Core.Function;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Function
{
    public class UserPasswordResetRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(UserFieldEnum.UserName);
            string loginProvider = GetFieldValue(UserFieldEnum.LoginProvider);

            if (UserBusiness.ResetPasswordRequest(
                Request.RawRequestID,
                userName,
                loginProvider,
                out object userToken))
            {
                ResponseCode = ResponseEnum.Success;
                Content = userToken;
            }
        }
    }
}
