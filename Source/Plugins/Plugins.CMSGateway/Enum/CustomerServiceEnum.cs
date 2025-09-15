using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Extension;

namespace Plugins.CMSGateway.Enum
{
    internal static class CustomerServiceEnum
    {
        public static readonly InsensitiveList LockCardReasons;

        static CustomerServiceEnum()
        {
            LockCardReasons = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.LockCardReasons);
        }
    }
}