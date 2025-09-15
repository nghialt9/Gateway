using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;

using ServiceGateway.Core.Function;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Function
{
    public class UserPasswordResetConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string tokenCode = GetFieldValue("TokenCode");
            string userName = GetFieldValue(UserFieldEnum.UserName);
            string passwordNew = GetFieldValue(UserFieldEnum.Password);
            string passwordConfirm = GetFieldValue(UserFieldEnum.PasswordConfirm);
            string loginProvider = GetFieldValue(UserFieldEnum.LoginProvider);

            if (UserBusiness.ResetPasswordConfirm(
                Request.RawRequestID,
                userName,
                tokenCode,
                passwordNew,
                passwordConfirm,
                loginProvider,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
