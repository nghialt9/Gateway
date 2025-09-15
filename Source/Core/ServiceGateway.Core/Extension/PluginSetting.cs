using System.Reflection;
using ServiceGateway.Core.Global;

namespace ServiceGateway.Core.Extension
{
    public static class PluginSetting
    {
        public static string Get(string key)
        {
            return SettingBase.Get(Assembly.GetCallingAssembly(), key);
        }

        public static T Get<T>(string key)
        {
            return SettingBase.Get<T>(Assembly.GetCallingAssembly(), key);
        }

        public static string GetConnectionString(string key)
        {
            return SettingBase.GetConnectionString(key);
        }
    }
}