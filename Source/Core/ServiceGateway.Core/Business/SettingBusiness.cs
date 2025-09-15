using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;
using ServiceGateway.Security;

namespace ServiceGateway.Core.Business
{
    internal static class SettingBusiness
    {
        /// <summary>
        ///     Load application setting
        /// </summary>
        public static void LoadSetting(
            Setting setting,
            Assembly assembly,
            NameValueCollection userSetting)
        {
            string assemblyName = assembly.GetName().Name;
            List<SettingData> databaseSetting = QueryListSettings();
            LoadSetting(assemblyName, setting, databaseSetting, userSetting);
        }

        /// <summary>
        /// Load plugin setting
        /// </summary>
        public static void LoadSetting(Setting setting, Assembly assembly)
        {
            string assemblyName = assembly.GetName().Name;
            string assemblyGUID = FunctionBase.GetGUID(assembly);
            List<SettingData> databaseSetting = QueryListSettings(assemblyGUID);
            LoadSetting(assemblyName, setting, databaseSetting, null);
        }

        private static void LoadSetting(
            string assemblyName,
            Setting setting,
            IReadOnlyCollection<SettingData> databaseSetting,
            NameValueCollection userSetting)
        {
            if (databaseSetting.Count == 0)
            {
                LogController.LogInfo(
                    string.Format(ResourceEnum.AssemblySettingNotFound, assemblyName),
                    MessageTypeEnum.Warning);
                return;
            }


            // Read Setting
            foreach (SettingData settingInfo in databaseSetting)
            {
                // Prepare Data
                string key = settingInfo.SettingName;
                string data = userSetting == null
                    ? settingInfo.SettingValue
                    : userSetting[key] ?? settingInfo.SettingValue;
                object value = GetValue(assemblyName, data, settingInfo);


                // Flow Control
                if (settingInfo.IsGlobal)
                {
                    string type = settingInfo.SettingType.ToLower();
                    if (type == DataTypeEnum.Connection)
                    {
                        SettingBase.AddConnection(key, value.ToString());
                    }
                    else
                    {
                        SettingBase.MergeSetting(key, value, type);
                    }
                }
                else
                {
                    setting.Add(key, value);
                }
            }
        }

        private static object GetValue(string assemblyName, string value, SettingData settingInfo)
        {
            string type = settingInfo.SettingType.ToLower();
            string defaultValue = settingInfo.DefaultValue;
            switch (type)
            {
                case DataTypeEnum.Boolean:
                    return GetBooleanValue(value, defaultValue);

                case DataTypeEnum.File:
                    return GetFileValue(assemblyName, value, defaultValue);

                case DataTypeEnum.Folder:
                    return GetFolderValue(value, defaultValue);

                case DataTypeEnum.Image:
                    return GetImageValue(assemblyName, value, defaultValue);

                case DataTypeEnum.Integer:
                case DataTypeEnum.Megabyte:
                case DataTypeEnum.Second:
                    int min = (int) settingInfo.MinValue;
                    int max = (int) settingInfo.MaxValue;
                    return GetNumericValue(value, defaultValue, min, max, type);

                case DataTypeEnum.Money:
                    return GetMoneyValue(value, defaultValue, settingInfo.MinValue, settingInfo.MaxValue);

                case DataTypeEnum.Float:
                    float minValue = (float) settingInfo.MinValue;
                    float maxValue = (float) settingInfo.MaxValue;
                    return GetFloatValue(value, defaultValue, minValue, maxValue);

                case DataTypeEnum.List:
                    return GetListValue(value, defaultValue);

                default:
                    bool isEncrypt = settingInfo.IsEncrypt;
                    value = GetStringValue(value, defaultValue);
                    return isEncrypt
                        ? CryptographyBase.DecryptSymmetric(Key.MasterKey, value)
                        : value;
            }
        }

        private static bool GetBooleanValue(string value, string defaultValue)
        {
            if (bool.TryParse(value, out bool result) == false)
            {
                bool.TryParse(defaultValue, out result);
            }
            return result;
        }

        private static string GetFileValue(string assemblyName, string value, string defaultValue)
        {
            string assemblyPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
            string fileName = FunctionBase.GetCoalesceString(value, defaultValue);
            string filePath = $"{assemblyPath}Resources/{assemblyName}/{fileName}";
            return FunctionBase.ReadFile(filePath);
        }

        private static string GetImageValue(string assemblyName, string value, string defaultValue)
        {
            string assemblyPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
            string fileName = FunctionBase.GetCoalesceString(value, defaultValue);
            string filePath = $"{assemblyPath}Resources/{assemblyName}/{fileName}";
            return ImageBusiness.GetBase64StringFromFile(filePath);
        }

        private static string GetFolderValue(string value, string defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                value = defaultValue;
            }
            if (value.IndexOf(CharacterEnum.Colon, StringComparison.Ordinal) < 0)
            {
                value = ApplicationSetting.Get(SettingEnum.ApplicationPath) + value;
            }
            return FunctionBase.ConvertToPathFormat(value);
        }

        private static int GetNumericValue(string value, string defaultValue, int min, int max, string type)
        {
            if (int.TryParse(value, out int result) == false
                || result < min
                || max > 0 && result > max)
            {
                int.TryParse(defaultValue, out result);
            }

            switch (type)
            {
                case DataTypeEnum.Megabyte:
                    return result * UnitEnum.Megabyte;

                case DataTypeEnum.Second:
                    return result * UnitEnum.Second;

                default:
                    return result;
            }
        }

        private static decimal GetMoneyValue(string value, string defaultValue, decimal min, decimal max)
        {
            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result) == false
                || result < min
                || max > 0 && result > max)
            {
                decimal.TryParse(defaultValue, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
            }
            return result;
        }

        private static float GetFloatValue(string value, string defaultValue, float min, float max)
        {
            if (float.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out float result) == false
                || result < min
                || max > 0 && result > max)
            {
                float.TryParse(defaultValue, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
            }
            return result;
        }

        private static string GetStringValue(string value, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        private static InsensitiveList GetListValue(string value, string defaultValue)
        {
            string data = string.IsNullOrWhiteSpace(value) ? defaultValue : value;
            string[] list = data.Split(
                new[] { CharacterEnum.Comma, CharacterEnum.Semicolon },
                StringSplitOptions.RemoveEmptyEntries);
            return new InsensitiveList(list);
        }

        /// <summary>
        ///     Load setting from database
        /// </summary>
        public static List<SettingData> QueryListSettings(string assemblyGUID = null)
        {
            return new SettingProvider().QueryListSettings(assemblyGUID);
        }
    }
}