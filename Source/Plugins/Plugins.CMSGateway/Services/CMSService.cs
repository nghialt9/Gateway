using Plugins.CMSGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;

namespace Plugins.CMSGateway.Services
{
    public class CMSService : SFTPService
    {
        private static readonly int CMSPort;
        private static readonly string CMSHostName;
        private static readonly string CMSUsername;
        private static readonly string CMSPassword;

        static CMSService()
        {
            CMSPort = PluginSetting.Get<int>(PluginSettingEnum.CMSPort);
            CMSHostName = PluginSetting.Get(PluginSettingEnum.CMSHostName);
            CMSUsername = PluginSetting.Get(PluginSettingEnum.CMSUsername);
            CMSPassword = PluginSetting.Get(PluginSettingEnum.CMSPassword);
        }

        public CMSService() : base(CMSHostName, CMSUsername, CMSPassword, CMSPort)
        {
        }

        public CMSService(string CMSHostName, string CMSUsername, string CMSPassword, int CMSPort) : base(CMSHostName, CMSUsername, CMSPassword, CMSPort)
        {
        }
    }
}
