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
    public sealed class CustomerAccountLoginFunction : MasterFunction
    {
        public override void Execute()
        {
            DeviceData deviceInfo = new DeviceData();
            deviceInfo.DeviceID = GetFieldValue(PluginFieldEnum.DeviceID);
            deviceInfo.DeviceModel = GetFieldValue(PluginFieldEnum.DeviceModel);
            deviceInfo.DeviceOSVersion = GetFieldValue(PluginFieldEnum.DeviceOSVersion);
            deviceInfo.IsMockLocation = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsMockLocation));
            deviceInfo.IsJailBroken = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsJailBroken));

            AuthenticateData authenticate = new AuthenticateData();
            authenticate.RequestID = RequestID;
            authenticate.RawRequestID = Request.RawRequestID;
            authenticate.ChannelID = Request.ChannelID;
            authenticate.UserName = GetFieldValue(PluginFieldEnum.UserName);
            authenticate.Password = GetFieldValue(PluginFieldEnum.Password);
            authenticate.Device = deviceInfo;

            if (UserAccountBusiness.Login(
                authenticate,
                out CustomerAccountData customerAccount,
                out ResponseCode,
                out Description))
            {
                Content = customerAccount;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}