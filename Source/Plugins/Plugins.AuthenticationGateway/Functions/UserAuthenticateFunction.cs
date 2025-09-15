using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class UserAuthenticateFunction : MasterFunction
    {
        public override void Execute()
        {
            string username = GetFieldValue(UserFieldEnum.UserName);
            string password = GetFieldValue(UserFieldEnum.Password);
            string loginProvider = GetFieldValue(UserFieldEnum.LoginProvider);

            if (UserBusiness.ValidateUser(
                Request.RawRequestID,
                username,
                password,
                loginProvider,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}