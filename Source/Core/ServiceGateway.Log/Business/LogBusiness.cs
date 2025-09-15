using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Log.Extension;
using ServiceGateway.Log.Models;
using ServiceGateway.Log.Providers;
using ServiceGateway.Model.Enum;

using ServiceStack.Text;
using ServiceStack.Text.Json;

namespace ServiceGateway.Log.Business
{
    public static class LogBusiness
    {
        private const string JSONContent = "\"Time\":\"{0}\",\"Message\":\"{1}\",\"Type\":\"{2}\",\"Content\":{3},\"ContentType\":\"{4}\"";
        private static string LogConnection;

        public static void Initialize(string logConnection)
        {
            LogConnection = logConnection;
        }

        private static string GetCurrentTime()
        {
            return DateTime.Now.ToString(PatternEnum.TimeLog);
        }

        private static string AppendTime(string message)
        {
            string time = GetCurrentTime();
            return $"{time} | {message}";
        }

        public static string Emboss(string message)
        {
            return $"{LogTagEnum.OpenEmbossTag}{message}{LogTagEnum.CloseEmbossTag}";
        }

        public static string FormatMessage(string message)
        {
            return AppendTime(message);
        }

        public static string GetInformationMessage(string message, string messageType)
        {
            string prefix;
            switch (messageType)
            {
                case MessageTypeEnum.Information:
                    prefix = "INFO: ";
                    break;

                case MessageTypeEnum.Warning:
                    prefix = "WARNING: ";
                    break;

                case MessageTypeEnum.Error:
                    prefix = "ERROR: ";
                    break;

                default:
                    prefix = string.Empty;
                    break;
            }

            return FormatMessage($"{prefix}{message}");
        }

        public static string GetExceptionMessage(Exception exception)
        {
            string guide = string.Empty;
            if (exception.Data.Contains(FieldEnum.RequestID))
            {
                guide = $" | Search Key: {exception.Data[FieldEnum.RequestID]}";
            }

            return $"Exception: {exception.Message}{guide}";
        }

        public static string GetMessage(
            string message,
            object content,
            string contentType = ContentEnum.Text)
        {
            Type type = content.GetType();
            string time = GetCurrentTime();

            if (type.IsPrimitive
                || type == typeof(string)
                || type == typeof(StringBuilder))
            {
                string value = (content + string.Empty).Trim();
                if (JsonUtils.IsJsObject(value) == false && JsonUtils.IsJsArray(value) == false)
                {
                    return string.Format(JSONContent,
                        time,
                        message,
                        "String",
                        $"\"{FunctionBase.EscapeJSON(value)}\"",
                        contentType);
                }
                else
                {
                    return string.Format(JSONContent,
                        time,
                        message,
                        "String",
                        value,
                        ContentEnum.JSON);
                }
            }


            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (PropertyInfo property in type.GetProperties())
            {
                string name = property.Name;
                object value = property.GetValue(content, null);
                dictionary.Add(name, GetContent(name, value));
            }

            foreach (FieldInfo field in type.GetFields())
            {
                string name = field.Name;
                object value = field.GetValue(content);
                dictionary.Add(name, GetContent(name, value));
            }

            return string.Format(
                JSONContent,
                time,
                message,
                type.GetTypeInfo().Name,
                FunctionBase.Serialize(dictionary),
                ContentEnum.JSON);
        }


        private static object GetContent(string name, object content)
        {
            if (content == null)
            {
                return null;
            }


            Type type = content.GetType();
            if (type != typeof(string))
            {
                return content;
            }


            string value = content + string.Empty;
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }


            // Bypass Field
            if (LogController.IsBypassField(name))
            {
                return $"Length={value.Length} <span class='el-icon-edit'></span> <b>Bypassed</b>";
            }


            // Sensitive Field
            if (LogController.IsSensitiveField(name))
            {
                return $"{FunctionBase.MaskSensitiveField(name, value)} <span class='el-icon-edit'></span> <b>Masked</b>";
            }


            // Normal Field
            if (LogController.IsDataField(name) == false)
            {
                return value;
            }

            // Data Field: Array
            if (value.StartsWith(CharacterEnum.OpenSquareBracket))
            {
                List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
                JsonArrayObjects array = JsonArrayObjects.Parse(value);
                foreach (JsonObject item in array)
                {
                    Dictionary<string, object> dictFields = new Dictionary<string, object>();
                    foreach (KeyValuePair<string, string> pair in item)
                    {
                        dictFields.Add(pair.Key, GetContent(pair.Key, pair.Value));
                    }

                    list.Add(dictFields);
                }

                return list;
            }

            // Data Field: Object
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            JsonObject jsonObject = JsonObject.Parse(value);
            foreach (string key in jsonObject.Keys)
            {
                string json = string.Empty;
                if (jsonObject[key] != null)
                {
                    json = jsonObject[key].StartsWith(CharacterEnum.OpenSquareBracket) ||
                           jsonObject[key].StartsWith(CharacterEnum.OpenCurlyBracket)
                        ? jsonObject.GetUnescaped(key)
                        : jsonObject[key];
                }

                dictionary.Add(key, GetContent(key, json));
            }

            return dictionary;
        }


        private static string GetMessage(string name, string value, string contentType, int level)
        {
            string indent = new string('\t', level);
            StringBuilder message = new StringBuilder();
            message.Append($"{indent}{name}: ");

            // Empty value => Return
            if (string.IsNullOrWhiteSpace(value) || value.Length == 0)
            {
                return message.ToString();
            }

            // Case by case
            if (LogController.IsBypassField(name))
            {
                message.Append($"Length={value.Length}");
            }
            else if (LogController.IsSensitiveField(name))
            {
                message.Append(FunctionBase.MaskSensitiveField(name, value));
            }
            else if (contentType == ContentEnum.Text
                || LogController.IsDataField(name) == false)
            {
                message.Append(value);
            }
            else
            {
                // Data Field (JSON, XML)
                message.Append(GetMessage(value, contentType, level + 1));
            }

            return message.ToString();
        }

        private static string GetMessage(string content, string contentType, int level)
        {
            string indent = new string('\t', level);
            StringBuilder message = new StringBuilder();

            if (contentType == ContentEnum.JSON)
            {
                // JSON Array
                if (content.StartsWith(CharacterEnum.OpenSquareBracket))
                {
                    message.Append($"{Environment.NewLine}{indent}{CharacterEnum.OpenSquareBracket}");
                    List<string> list = FunctionBase.Deserialize<List<string>>(content);
                    foreach (string value in list)
                    {
                        message.Append(GetMessage(value, contentType, level + 1));
                    }

                    message.Append($"{Environment.NewLine}{indent}{CharacterEnum.CloseSquareBracket}");
                }
                else if (content.StartsWith(CharacterEnum.OpenCurlyBracket))
                {
                    InsensitiveDictionary<string> dictionary =
                        FunctionBase.Deserialize<InsensitiveDictionary<string>>(content);
                    foreach (KeyValuePair<string, string> pair in dictionary)
                    {
                        message.Append(Environment.NewLine + GetMessage(pair.Key, pair.Value, contentType, level));
                    }
                }
                else
                {
                    message.Append($"{Environment.NewLine}{indent}{content}");
                }
            }
            else
            {
                // XML Format
                XDocument document = XDocument.Parse($"<root>{content}</root>");
                message.Append(FunctionBase.GetInnerXML(document.Root, false));
            }

            return message.ToString();
        }

        public static bool InsertLog(LogChain chain)
        {
            RequestLogData log = new RequestLogData();
            log.MerchantID = chain.MerchantID;
            log.ChannelID = chain.ChannelID;
            log.ClientUserName = chain.ClientUserName;
            log.RequestID = chain.RequestID;
            log.RequestDateTime = chain.RequestDateTime;
            log.FunctionName = chain.FunctionName;
            log.ResponseCode = chain.ResponseCode;
            log.ResponseDescription = chain.ResponseDescription;
            log.ResponseTime = chain.GetResponseTime();
            log.TotalTime = chain.GetTotalTime();
            log.IsHasError = chain.IsHasError;
            log.DateTimeCreate = long.Parse(chain.DateTimeLog.ToString(PatternEnum.DateTime));
            log.ChainKey = chain.ChainKey;
            log.ChainValue = chain.ChainValue;

            foreach (string json in chain.MessageBuilder)
            {
                JsonObject jsonObject = JsonObject.Parse(json);
                RequestLogItemData item = new RequestLogItemData();
                item.LogType = jsonObject["Type"];
                item.LogMessage = jsonObject["Message"];
                item.ContentType = jsonObject["ContentType"];
                item.TimeCreate = jsonObject["Time"];

                string logContent;
                try
                {
                    logContent = item.ContentType == ContentEnum.JSON
                               ? FunctionBase.Serialize(jsonObject.Get<JsonObject>("Content"))
                               : jsonObject["Content"];
                }
                catch
                {
                    logContent = jsonObject["Content"];
                }

                item.LogContent = logContent;
                log.Items.Add(item);
            }

            if (LogController.LogDatabase == false)
            {
                return true;
            }

            try
            {
                bool result = new LogProvider(LogConnection).InsertLogRequest(log);
                return result;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }
    }
}