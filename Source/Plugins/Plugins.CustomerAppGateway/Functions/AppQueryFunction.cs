using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class AppQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string versionName = GetFieldValue(PluginFieldEnum.AppVersionName);
            //string versionCode = GetFieldValue(PluginFieldEnum.AppVersionCode);
            string devicePlatform = GetFieldValue(PluginFieldEnum.DevicePlatform);

            Content = AppBusiness.GetAppInfo(versionName, devicePlatform);
            ResponseCode = ResponseEnum.Success;
        }
    }
}