using System.Configuration;
using System.IO;
using System.Reflection;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Enum;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Security;

namespace ServiceGateway.Core.Global
{
    internal static class SettingBase
    {
        private static readonly Setting CoreSetting = new Setting();

        private static readonly InsensitiveDictionary<Setting> AssemblySetting =
            new InsensitiveDictionary<Setting>();

        private static readonly InsensitiveDictionary<string> ConnectionSetting =
            new InsensitiveDictionary<string>();


        static SettingBase()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();


            // Application Path
            string applicationPath = FunctionBase
                .ConvertToPathFormat(Path.GetDirectoryName(assembly.Location));
            CoreSetting.Add(SettingEnum.ApplicationPath, applicationPath);


            #region Database Connection Configuration
            {
                BindConnection();
            }
            #endregion

            #region User Configuration
            {
                SettingBusiness
                    .LoadSetting(CoreSetting, assembly, ConfigurationManager.AppSettings);
            }
            #endregion
        }


        public static bool AddConnection(string name, string connectionString)
        {
            if (ConnectionSetting.ContainsKey(name))
            {
                return false;
            }

            ConnectionSetting.Add(name, connectionString);
            return true;
        }

        public static void AddSetting(string key, object value)
        {
            CoreSetting.Add(key, value);
        }

        private static void BindConnection()
        {
            string key = Key.MasterKey;
            foreach (ConnectionStringSettings setting in ConfigurationManager.ConnectionStrings)
            {
                string name = setting.Name;
                if (name == "LocalSqlServer")
                {
                    continue;
                }

                string connectionString =
                    CryptographyBase.DecryptSymmetric(key, setting.ConnectionString);

                AddConnection(name, connectionString);
            }
        }


        public static string Get(string key)
        {
            return CoreSetting.Get(key);
        }

        public static T Get<T>(string key)
        {
            return CoreSetting.Get<T>(key);
        }

        public static T Get<T>(string key, T defaultValue)
        {
            return CoreSetting.Contain(key) 
                ? CoreSetting.Get<T>(key)
                : defaultValue;
        }

        public static string Get(Assembly assembly, string key)
        {
            return Get<string>(assembly, key);
        }

        public static T Get<T>(Assembly assembly, string key)
        {
            string assemblyGUID = FunctionBase.GetGUID(assembly);
            return AssemblySetting[assemblyGUID].Get<T>(key);
        }

        public static string GetConnectionString(string key)
        {
            return ConnectionSetting.GetValue(key);
        }

        public static bool InjectSetting(Assembly assembly)
        {
            string assemblyGUID = FunctionBase.GetGUID(assembly);
            if (AssemblySetting.ContainsKey(assemblyGUID))
            {
                return false;
            }

            Setting setting = new Setting();
            AssemblySetting.Add(assemblyGUID, setting);
            SettingBusiness.LoadSetting(setting, assembly);
            return true;
        }

        public static Setting GetSetting()
        {
            return CoreSetting;
        }

        public static void MergeSetting(string key, object value, string type)
        {
            if (type.ToLower() == DataTypeEnum.List)
            {
                InsensitiveList listData = value as InsensitiveList;
                InsensitiveList list;
                if (CoreSetting.Contain(key))
                {
                    list = Get<InsensitiveList>(key);
                }
                else
                {
                    list = new InsensitiveList();
                    CoreSetting.Add(key, list);
                }

                if (listData == null)
                {
                    return;
                }
                foreach (string data in listData)
                {
                    list.Add(data);
                }
            }
            else
            {
                CoreSetting.Add(key, value);
            }
        }
    }
}