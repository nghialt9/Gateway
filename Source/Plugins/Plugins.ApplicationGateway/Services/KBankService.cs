using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;

namespace Plugins.ApplicationGateway.Services
{
    public class KBankService : SFTPService
    {
        private static readonly int KBankPort;
        private static readonly string KBankHostName;
        private static readonly string KBankUsername;
        private static readonly string KBankPassword;

        static KBankService()
        {
            KBankPort = PluginSetting.Get<int>(PluginSettingEnum.KBankSFTPPort);
            KBankHostName = PluginSetting.Get(PluginSettingEnum.KBankSFTPHostName);
            KBankUsername = PluginSetting.Get(PluginSettingEnum.KBankSFTPUsername);
            KBankPassword = PluginSetting.Get(PluginSettingEnum.KBankSFTPPassword);
        }

        public KBankService() : base(KBankHostName, KBankUsername, KBankPassword, KBankPort)
        {
        }
    }
}