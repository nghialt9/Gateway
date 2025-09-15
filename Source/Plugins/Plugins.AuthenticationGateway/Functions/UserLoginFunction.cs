using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;

using ServiceGateway.Core.Function;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Function
{
    public sealed class UserLoginFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(UserFieldEnum.UserName);
            string password = GetFieldValue(UserFieldEnum.Password);
            string loginProvider = GetFieldValue(UserFieldEnum.LoginProvider);

            if (UserBusiness.Login(
                Request.RawRequestID,
                userName,
                password,
                loginProvider,
                out object user,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
                Content = user;
            }
        }
    }
}