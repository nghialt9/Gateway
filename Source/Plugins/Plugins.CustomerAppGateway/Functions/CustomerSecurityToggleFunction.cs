using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerSecurityToggleFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            bool.TryParse(GetFieldValue(PluginFieldEnum.IsEnable), out bool isEnable);
            DeviceData deviceInfo = new DeviceData();
            deviceInfo.DeviceID = GetFieldValue(PluginFieldEnum.DeviceID);
            deviceInfo.SecurityType = GetFieldValue(PluginFieldEnum.SecurityType);

            bool result = UserAccountBusiness.ToggleSecurityToken(customerProfile.UserID, deviceInfo, isEnable);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}