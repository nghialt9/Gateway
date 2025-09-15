using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public sealed class CustomerAccountRegisterFunction : MasterFunction
    {
        public override void Execute()
        {
            DeviceData deviceInfo = new DeviceData();
            deviceInfo.DeviceID = GetFieldValue(PluginFieldEnum.DeviceID);
            deviceInfo.DeviceModel = GetFieldValue(PluginFieldEnum.DeviceModel);
            deviceInfo.DeviceOSVersion = GetFieldValue(PluginFieldEnum.DeviceOSVersion);

            UserProfileData profile = new UserProfileData();
            profile.IdentityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            profile.FullName = GetFieldValue(PluginFieldEnum.FullName);
            profile.IsHasCard = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsHasCard));

            AuthenticateData authenticate = new AuthenticateData();
            authenticate.RequestID = RequestID;
            authenticate.RawRequestID = Request.RawRequestID;
            authenticate.ChannelID = Request.ChannelID;
            authenticate.UserName = GetFieldValue(PluginFieldEnum.UserName);
            authenticate.Password = GetFieldValue(PluginFieldEnum.Password);
            authenticate.Profile = profile;
            authenticate.Device = deviceInfo;

            if (UserAccountBusiness.RegisterAccount(
                authenticate,
                out CustomerAccountData customerAccount,
                out ResponseCode,
                out Description))
            {
                if (profile.IsHasCard)
                {
                    UserAccountBusiness.CheckExistUpdateInfoPhoneNumber(customerAccount.PhoneNumber, customerAccount.AccountNumber);
                }
                Content = customerAccount;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}