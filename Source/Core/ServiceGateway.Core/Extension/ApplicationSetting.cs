
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Security;

namespace ServiceGateway.Core.Extension
{
    public static class ApplicationSetting
    {
        public static string ApplicationID { get; private set; } = "0";

        public static string ApplicationName { get; private set; } = "Service Gateway";

        public static bool IsMonitor { get; } = SettingBase.Get<bool>(SettingEnum.LogMonitor);

        public static readonly string MasterKey = Key.MasterKey;


        public static string Get(string key)
        {
            return SettingBase.Get(key);
        }

        public static T Get<T>(string key)
        {
            return SettingBase.Get<T>(key);
        }

        public static T Get<T>(string key, T defaultValue)
        {
            return SettingBase.Get(key, defaultValue);
        }

        public static string GetConnectionString(string key)
        {
            return SettingBase.GetConnectionString(key);
        }

        public static void BindSetting(ApplicationData application)
        {
            ApplicationID = application.ApplicationID.ToString();
            ApplicationName = application.ApplicationName;

            SettingBase.AddSetting(SettingEnum.ApplicationID, ApplicationID);
            SettingBase.AddSetting(SettingEnum.ApplicationName, ApplicationName);
        }

        public static Setting GetSetting()
        {
            return SettingBase.GetSetting();
        }
    }
}