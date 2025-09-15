using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;

using ServiceGateway.Core.Function;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Function
{
    public class UserPasswordUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(UserFieldEnum.UserName);
            string passwordNew = GetFieldValue(UserFieldEnum.Password);
            string passwordOld = GetFieldValue(UserFieldEnum.PasswordOld);
            string passwordConfirm = GetFieldValue(UserFieldEnum.PasswordConfirm);
            string loginProvider = GetFieldValue(UserFieldEnum.LoginProvider);

            if (passwordOld == passwordConfirm)
            {
                ResponseCode = PluginResponseEnum.PasswordUpdateFailed;
                Description = PluginResponseEnum.GetDescription(ResponseCode);
                return;
            }

            if(UserBusiness.ChangePassword(
                Request.RawRequestID,
                userName,
                passwordOld,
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