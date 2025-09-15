using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class GPSTrackingVerifyUserFunction : MasterFunction
    {
        public override void Execute()
        {
            string email = GetFieldValue(UserFieldEnum.Email);
            string password = GetFieldValue(UserFieldEnum.Password);
            bool isAdmin = FunctionBase.ConvertToBool(GetFieldValue(UserFieldEnum.IsAdmin));
            bool isBypassPassword = FunctionBase.ConvertToBool(GetFieldValue(UserFieldEnum.IsBypassPassword));

            if (GPSTrackingBusiness.Authenticate(Request.RawRequestID,
                email, password, isAdmin, isBypassPassword,
                out GPSTrackingUserData saleAccount,
                out ResponseCode,
                out Description))
            {
                Content = saleAccount;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
