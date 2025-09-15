using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Linq;

using Aspose.Words;
using Aspose.Words.Drawing;
using Aspose.Words.Replacing;
using Aspose.Words.Saving;
using Microsoft.IdentityModel.Tokens;

using OfficeOpenXml;
using OfficeOpenXml.Table;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;

using ServiceStack;
using ServiceStack.Text;

namespace ServiceGateway.Library.Global
{
    public static class FunctionBase
    {
        private static readonly MethodInfo MethodLogError;
        private const string AsposeLicenseKey = "PExpY2Vuc2U+DQo8RGF0YT4NCjxMaWNlbnNlZFRvPkZsdW9yIEZlZGVyYWwgU2VydmljZXM8L0xpY2Vuc2VkVG8+DQo8RW1haWxUbz50LmoudHVtbGluQGZsdW9yLmNvbTwvRW1haWxUbz4NCjxMaWNlbnNlVHlwZT5TaXRlIFNtYWxsIEJ1c2luZXNzPC9MaWNlbnNlVHlwZT4NCjxMaWNlbnNlTm90ZT5MaW1pdGVkIHRvIDEwIHBoeXNpY2FsIGxvY2F0aW9ucywgbm90IHRvIGV4Y2VlZCAxMCBkZXZlbG9wZXJzPC9MaWNlbnNlTm90ZT4NCjxPcmRlcklEPjE5MDUwMTA5MDUxMzwvT3JkZXJJRD4NCjxVc2VySUQ+NDEyNTc3PC9Vc2VySUQ+DQo8T0VNPlRoaXMgaXMgbm90IGEgcmVkaXN0cmlidXRhYmxlIGxpY2Vuc2U8L09FTT4NCjxQcm9kdWN0cz4NCjxQcm9kdWN0PkFzcG9zZS5Ub3RhbCBmb3IgLk5FVDwvUHJvZHVjdD4NCjwvUHJvZHVjdHM+DQo8RWRpdGlvblR5cGU+RW50ZXJwcmlzZTwvRWRpdGlvblR5cGU+DQo8U2VyaWFsTnVtYmVyPjU3Y2JkY2I1LWU2NTctNGVkMS1hZWQyLWIyNjEzYmRkMzUxNzwvU2VyaWFsTnVtYmVyPg0KPFN1YnNjcmlwdGlvbkV4cGlyeT4yMDIxMDEwNjwvU3Vic2NyaXB0aW9uRXhwaXJ5Pg0KPExpY2Vuc2VWZXJzaW9uPjMuMDwvTGljZW5zZVZlcnNpb24+DQo8TGljZW5zZUluc3RydWN0aW9ucz5odHRwczovL3B1cmNoYXNlLmFzcG9zZS5jb20vcG9saWNpZXMvdXNlLWxpY2Vuc2U8L0xpY2Vuc2VJbnN0cnVjdGlvbnM+DQo8L0RhdGE+DQo8U2lnbmF0dXJlPkdOY3pidW9Ld0VFS0NRSmFRbFR1Z0Z0MzBwQndnQUVmUEFmSUNaNnY2K0NFK0FCZ202Y2JsUDhJL0tNcUppV0ZBTVRmMS9qUlhSNjFTcUtSRnBwRmwrVzFydm5kMjZZWDlmUWtJM2IvNFZxMkpIRHIxNWNaYkZOeEhtUkFBalc2Vy9iR1JjZlZCc25JRzhYc0Q3eXJwODE0Nkc4emJ5WDJCSjA1SlRDVDJZYz08L1NpZ25hdHVyZT4NCjwvTGljZW5zZT4=";
        private static readonly string[] Digit = { "không ", "một ", "hai ", "ba ", "bốn ", "năm ", "sáu ", "bảy ", "tám ", "chín " };
        private static readonly string[] Money = { "", "nghìn", "triệu", "tỷ", "nghìn", "triệu" };
        private static readonly string[] Ext = { "linh ", "mốt ", "lăm ", "mươi ", "mười ", "trăm " };

        static FunctionBase()
        {
            MethodLogError = GetMethodInfo(
                "ServiceGateway.Log", "ServiceGateway.Log.Controllers.LogController",
                "LogError", typeof(Exception), typeof(bool));

            using (Stream stream = new MemoryStream(Convert.FromBase64String(AsposeLicenseKey)))
            {
                License license = new License();
                license.SetLicense(stream);
            }
        }

        private static MethodInfo GetMethodInfo(
            string assemblyName, string className,
            string methodName, params Type[] parameterTypes)
        {
            Type type = GetAssemblyType(assemblyName, className);
            return GetAssemblyMethod(type, methodName, parameterTypes);
        }

        public static Type GetAssemblyType(string assemblyName, string className)
        {
            try
            {
                return Type.GetType($"{className}, {assemblyName}");
            }
            catch
            {
                return null;
            }
        }

        public static MethodInfo GetAssemblyMethod(Type type, string methodName, params Type[] methodParameters)
        {
            return type?.GetMethod(methodName, methodParameters);
        }

        public static void Log(Exception exception)
        {
            if (MethodLogError != null)
            {
                MethodLogError.Invoke(null, new object[] { exception, false });
            }
        }


        /// <summary>
        ///     Create new folder if it is not exist
        /// </summary>
        public static bool CreateFolder(string folderPath)
        {
            try
            {
                if (Directory.Exists(folderPath) == false)
                {
                    Directory.CreateDirectory(folderPath);
                }

                return true;
            }
            catch (Exception exception)
            {
                Log(exception);
                return false;
            }
        }


        /// <summary>
        ///     Convert Object to Dictionary
        /// </summary>
        public static Dictionary<string, string> ConvertToDictionary<T>(T data) where T : class
        {
            return data
                .GetType()
                .GetProperties()
                .ToDictionary(
                    property => property.Name,
                    property => property.GetValue(data) + string.Empty);
        }


        /// <summary>
        ///     Convert DataTable to Dictionary
        /// </summary>
        public static Dictionary<string, string> ConvertToDictionary(DataRow row)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();

            foreach (DataColumn column in row.Table.Columns)
            {
                dictionary.Add(column.ColumnName, ToString(row[column]));
            }

            return dictionary;
        }


        /// <summary>
        ///     Convert folder path to general format.
        ///     Use slash instead of backslash and be sure it must end with slash character.
        /// </summary>
        public static string ConvertToPathFormat(string value)
        {
            List<string> list = new List<string> { CharacterEnum.Backslash, CharacterEnum.Slash };
            value += list.Contains(string.Empty + value[value.Length - 1]) ? string.Empty : CharacterEnum.Slash;
            return value
                .Replace(CharacterEnum.Backslash, CharacterEnum.Slash)
                .Replace(PatternEnum.FolderCurrent, string.Empty);
        }


        /// <summary>
        ///     Convert string to integer
        /// </summary>
        public static int ConvertToInteger(string value, int defaultValues = 0)
        {
            if (int.TryParse(value, out int result) == false)
            {
                result = defaultValues;
            }

            return result;
        }

        /// <summary>
        ///     Convert string to bool
        /// </summary>
        public static bool ConvertToBool(string value, bool defaultValues = false)
        {
            if (bool.TryParse(value, out bool result) == false)
            {
                result = defaultValues;
            }

            return result;
        }


        /// <summary>
        ///     Convert string to long
        /// </summary>
        public static long ConvertToLong(string value, long defaultValues = 0)
        {
            if (long.TryParse(value, out long result) == false)
            {
                result = defaultValues;
            }

            return result;
        }


        /// <summary>
        ///     Convert string data into InsensitiveDictionary
        /// </summary>
        public static InsensitiveDictionary<string> Deserialize(string data, string contentType = ContentEnum.JSON)
        {
            switch (contentType)
            {
                case ContentEnum.JSON:
                    return Deserialize<InsensitiveDictionary<string>>(data);

                case ContentEnum.XML:
                    return ParseXmlToDictionary<InsensitiveDictionary<string>>(data);

                default:
                    return null;
            }
        }


        /// <summary>
        ///     Convert string data into object
        /// </summary>
        public static T Deserialize<T>(string data, string contentType = ContentEnum.JSON) where T : class
        {
            try
            {
                switch (contentType)
                {
                    case ContentEnum.JSON:
                        return JsonSerializer.DeserializeFromString(data, typeof(T)) as T;

                    case ContentEnum.XML:
                        return XmlSerializer.DeserializeFromString(data, typeof(T)) as T;

                    default:
                        return null;
                }
            }
            catch (Exception exception)
            {
                Log(exception);
                return null;
            }
        }


        /// <summary>
        ///     Extract characters starting at the left side of text
        /// </summary>
        public static string ExtractLeft(string value, int length)
        {
            value = value + string.Empty;

            int maximumLength = Math.Min(length, value.Length);
            return value.Substring(0, maximumLength);
        }


        /// <summary>
        ///     Extract characters between start and end position
        /// </summary>
        public static string ExtractMiddle(string value, int startIndex, int endIndex)
        {
            return value.Remove(endIndex).Substring(startIndex);
        }


        /// <summary>
        ///     Extract characters starting at the right side of text
        /// </summary>
        public static string ExtractRight(string value, int length)
        {
            return value.Substring(value.Length - length);
        }


        /// <summary>
        ///     Mask card number
        /// </summary>
        public static string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                return string.Empty;
            }

            return cardNumber.Length < 16
                ? cardNumber
                : $"{ExtractLeft(cardNumber, 6)}{MaskData(cardNumber.Length - 10)}{ExtractRight(cardNumber, 4)}";
        }

        public static string MaskPhoneNumber(string value)
        {
            return value.Length <= 4
                ? value
                : $"{new string('X', value.Length - 4)}{ExtractRight(value, 4)}";
        }

        /// <summary>
        ///     Mask sensitive data with *
        /// </summary>
        public static string MaskData(int length)
        {
            return new string('X', length);
        }


        /// <summary>
        ///     Use to mask sensitive fields
        /// </summary>
        public static string MaskSensitiveField(string field, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            switch (field)
            {
                case FieldEnum.CardNumber:
                case FieldEnum.ISOF02:
                    return MaskCardNumber(value);

                case FieldEnum.ISOF35:
                    List<string> listData = value.Split('D', '=').ToList();
                    string cardNumber = FunctionBase.MaskCardNumber(listData[0]);
                    return cardNumber + FunctionBase.MaskData(value.Remove(0, cardNumber.Length).Length);

                default:
                    return MaskData(value.Length);
            }
        }


        /// <summary>
        ///     Convert xml string data into Dictionary
        /// </summary>
        public static T ParseXmlToDictionary<T>(string xml) where T : IDictionary<string, string>
        {
            XDocument document = XDocument.Parse(xml);
            T dictionary = Activator.CreateInstance<T>();
            if (document.Root == null)
            {
                return dictionary;
            }

            foreach (XElement element in document.Root.Elements())
            {
                string keyName = element.Name.LocalName;
                if (dictionary.ContainsKey(keyName) == false)
                {
                    dictionary.Add(keyName, element.Value);
                }
            }

            return dictionary;
        }

        public static byte[] ReadAllBytes(string path)
        {
            return File.Exists(path) == false ? new byte[0] : File.ReadAllBytes(path);
        }

        /// <summary>
        ///     Read file from disk
        /// </summary>
        public static string ReadFile(string path)
        {
            if (File.Exists(path) == false)
            {
                return null;
            }

            using (StreamReader reader = new StreamReader(path))
            {
                return reader.ReadToEnd();
            }
        }


        /// <summary>
        ///     Read file from stream
        /// </summary>
        public static string ReadFile(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }


        /// <summary>
        ///     Convert object to string data
        /// </summary>
        public static string Serialize<T>(T data, string contentType = ContentEnum.JSON) where T : class
        {
            try
            {
                switch (contentType)
                {
                    case ContentEnum.JSON:
                        return JsonSerializer.SerializeToString(data);

                    case ContentEnum.XML:
                        return SerializeToXML(data);

                    default:
                        return string.Empty;
                }
            }
            catch (Exception exception)
            {
                Log(exception);
                return string.Empty;
            }
        }


        public static string SerializeToXML<T>(T value) where T : class
        {
            string xml;
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
            using (MemoryStream writer = new MemoryStream())
            {
                serializer.Serialize(writer, value);
                writer.Position = 0;
                xml = new StreamReader(writer).ReadToEnd();
            }

            return xml;
        }


        /// <summary>
        ///     Get CDATA string
        /// </summary>
        public static string GetCDataSection(string xml)
        {
            return $"<![CDATA[{xml}]]>";
        }

        /// <summary>
        ///     Get InnerXML of XElement
        /// </summary>
        public static string GetInnerXML(XNode element, bool isIncludeRoot)
        {
            if (isIncludeRoot)
            {
                return element.ToString();
            }

            using (XmlReader reader = element.CreateReader())
            {
                reader.MoveToContent();
                return reader.ReadInnerXml();
            }
        }


        /// <summary>
        ///     Indicates whether a specified string is null, empty, or consists only of white-space characters.
        /// </summary>
        public static bool IsNullOrWhiteSpace(params string[] array)
        {
            return array.Any(string.IsNullOrWhiteSpace);
        }


        /// <summary>
        /// Determines whether is all items of the specified array are null or white space.
        /// </summary>
        public static bool IsAllNullOrWhiteSpace(params string[] array)
        {
            return array.All(string.IsNullOrWhiteSpace);
        }


        /// <summary>
        ///     Indicates whether a specified string is in array.
        /// </summary>
        public static bool IsInArray(string value, params string[] array)
        {
            return array.Any(data => value == data);
        }


        /// <summary>
        ///     Indicates whether a specified integer is in array.
        /// </summary>
        public static bool IsInArray(int value, params int[] array)
        {
            return array.Any(data => value == data);
        }


        /// <summary>
        ///     Indicates whether a specified long is in array.
        /// </summary>
        public static bool IsInArray(long value, params long[] parameters)
        {
            return parameters.Any(data => value == data);
        }


        /// <summary>
        ///     Return the first string which is not null, empty or consists only of white-space.
        /// </summary>
        public static string GetCoalesceString(params string[] parameter)
        {
            foreach (string data in parameter)
            {
                if (string.IsNullOrWhiteSpace(data) == false)
                {
                    return data;
                }
            }

            return string.Empty;
        }


        public static decimal GetCoalesceValue(params decimal[] parameter)
        {
            return parameter.FirstOrDefault(value => value > 0);
        }

        public static int GetCoalesceValue(params int[] parameter)
        {
            return parameter.FirstOrDefault(value => value > 0);
        }


        /// <summary>
        ///     Return the current Universal date time
        /// </summary>
        public static string GetCurrentUniversalTime()
        {
            return DateTime.UtcNow.ToString(PatternEnum.DateTimeUniversal);
        }


        /// <summary>
        ///     Return the current date time yyyyMMdd
        /// </summary>
        public static string GetCurrentDate()
        {
            return DateTime.Now.ToString(PatternEnum.Date);
        }


        /// <summary>
        ///     Return the current date time yyyyMMddHHmmss
        /// </summary>
        public static string GetCurrentDateTime()
        {
            return DateTime.Now.ToString(PatternEnum.DateTime);
        }

        public static long GetDateTimeModify()
        {
            return long.Parse(GetCurrentDateTime());
        }


        /// <summary>
        ///     Random an GUID
        /// </summary>
        public static string GetGUID(string pattern = PatternEnum.GuidDigits)
        {
            return Guid.NewGuid().ToString(pattern);
        }


        /// <summary>
        ///     Get Assembly GUID
        /// </summary>
        public static string GetGUID(Assembly assembly)
        {
            return assembly?.GetCustomAttribute<GuidAttribute>()?.Value;
        }


        /// <summary>
        ///     Get Class Type GUID
        /// </summary>
        public static string GetGUID(Type type)
        {
            return type?.GUID.ToString(PatternEnum.GuidDigits);
        }


        /// <summary>
        ///     Load Assembly to Bytes
        /// </summary>
        public static Assembly LoadAssembly(string assemblyPath)
        {
            try
            {
                return Assembly.LoadFrom(assemblyPath);
            }
            catch
            {
                return null;
            }
        }


        /// <summary>
        ///     Auto bind data from Dictionary to Type
        /// </summary>
        public static T AutoBind<T>(InsensitiveDictionary<string> dictData, Type sourceType) where T : class
        {
            if (dictData == null || dictData.Count == 0)
            {
                return null;
            }

            Type type = typeof(T);
            T instance = (T)Activator.CreateInstance(type);
            foreach (FieldInfo field in sourceType.GetFields())
            {
                string key = field.GetValue(null).ToString();
                type.GetProperty(field.Name)?.SetValue(instance, dictData.GetValue(key));
                type.GetField(field.Name)?.SetValue(instance, dictData.GetValue(key));
            }

            return instance;
        }


        /// <summary>
        ///     Format decimal to display
        /// </summary>
        public static string FormatDecimal(string value)
        {
            return ToDecimal(value, out decimal result)
                ? FormatDecimal(result)
                : value;
        }


        /// <summary>
        ///     Format decimal to display
        /// </summary>
        public static string FormatDecimal(decimal value)
        {
            return value.ToString(PatternEnum.Money, CultureInfo.InvariantCulture);
        }


        /// <summary>
        ///     Indicates whether a string is a number in range
        /// </summary>
        public static bool IsInvalidNumber(string value, decimal min, decimal max)
        {
            return decimal.TryParse(value, out decimal result) == false ||
                   IsInvalidNumber(result, min, max);
        }

        public static bool IsInvalidNumber(decimal value, decimal min, decimal max)
        {
            return value < min ||
                   value > max;
        }

        public static bool IsInvalidNumber(string value, int min, int max)
        {
            return int.TryParse(value, out int result) == false ||
                   IsInvalidNumber(result, min, max);
        }

        public static bool IsInvalidNumber(int value, int min, int max)
        {
            return value < min ||
                   value > max;
        }


        /// <summary>
        ///     Remove invalid characters follow the pattern
        /// </summary>
        public static string GetASCIIData(
            string value,
            PatternEnum.DataType dataType = PatternEnum.DataType.Alphanumeric,
            bool isUpperCase = true)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            // Strip all unicode characters
            value = RemoveUnicode(value);

            // Strip all special characters
            string regex = PatternEnum.GetRegex(dataType);
            if (string.IsNullOrWhiteSpace(regex) == false)
            {
                value = Regex.Replace(value, regex, string.Empty);
            }

            // Strip all redundancy space characters
            if (dataType == PatternEnum.DataType.Name || dataType == PatternEnum.DataType.Address)
            {
                value = Regex.Replace(value, "[ ]{2,}", " ");
            }

            return isUpperCase ? value.ToUpper() : value;
        }


        /// <summary>
        ///     Remove unicode characters
        /// </summary>
        public static string RemoveUnicode(string value)
        {
            string normalizedString = value.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();

            foreach (char c in normalizedString)
            {
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            value = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
            return value.Replace('\u0111', 'd').Replace('\u0110', 'D');
        }


        /// <summary>
        ///     Random a number
        /// </summary>
        public static string GetRandomNumber(int length)
        {
            string value = $"1{new string('0', length)}";
            if (int.TryParse(value, out int maxValue) == false)
            {
                maxValue = int.MaxValue;
            }

            Random random = new Random();
            int randNum = random.Next(maxValue);
            return randNum.ToString($"D{length}");
        }


        /// <summary>
        ///     Indicates a integer value is in range
        /// </summary>
        public static bool IsInRange(int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        public static bool IsInvalidDate(string value, string pattern = PatternEnum.Date)
        {
            return TryParse(value, out _, pattern) == false;
        }


        public static bool TryParse(
            string value,
            out DateTime result,
            params string[] formats)
        {
            try
            {
                return DateTime.TryParseExact(
                    value,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out result);
            }
            catch
            {
                result = DateTime.Now;
                return false;
            }
        }


        /// <summary>
        ///     Format Date to Display
        /// </summary>
        public static string FormatDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            bool isDateFormat = value.Length == PatternEnum.Date.Length;
            return DateTime.TryParseExact(value, isDateFormat ? PatternEnum.Date : PatternEnum.DateTime,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                ? date.ToString(isDateFormat ? PatternEnum.DateDisplay : PatternEnum.DateTimeDisplay)
                : string.Empty;
        }

        public static DateTime ToDateTime(
            this string value,
            string format = PatternEnum.DateTimeFullUniversal)
        {
            return DateTime.TryParseExact(
                value,
                format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime result)
                    ? result
                    : default;
        }

        public static string FormatDateTime(
            this DateTime value,
            string outFormat = PatternEnum.DateTime)
        {
            return value.ToString(outFormat);
        }


        /// <summary>
        ///     Convert to second
        /// </summary>
        public static int ConvertToSecond(int value, int defaultValue)
        {
            if (value <= 0)
            {
                value = defaultValue;
            }

            return value < UnitEnum.Second
                ? value * UnitEnum.Second
                : value;
        }


        /// <summary>
        ///     Convert string to Base64
        /// </summary>
        public static string ConvertToBase64String(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        }


        /// <summary>
        ///     Convert string to Base32
        /// </summary>
        public static string ConvertToBase32String(string value)
        {
            const int inByteSize = 8;
            const int outByteSize = 5;
            byte[] data = Encoding.UTF8.GetBytes(value);
            char[] alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".ToCharArray();
            StringBuilder result = new StringBuilder((data.Length + 7) * inByteSize / outByteSize);

            int i = 0, index = 0;
            while (i < data.Length)
            {
                byte currentByte = data[i];

                /* Is the current digit going to span a byte boundary? */
                int digit;
                if (index > inByteSize - outByteSize)
                {
                    int nextByte = i + 1 < data.Length ? data[i + 1] : 0;
                    digit = currentByte & (0xFF >> index);
                    index = (index + outByteSize) % inByteSize;
                    digit <<= index;
                    digit |= nextByte >> (inByteSize - index);
                    i++;
                }
                else
                {
                    digit = (currentByte >> (inByteSize - (index + outByteSize))) & 0x1F;
                    index = (index + outByteSize) % inByteSize;
                    if (index == 0)
                    {
                        i++;
                    }
                }

                result.Append(alphabet[digit]);
            }

            return result.ToString();
        }


        /// <summary>
        ///     Insert space at index
        /// </summary>
        public static string InsertSpace(string value, int length)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : Regex.Replace(value, $".{{{length}}}", "$0 ");
        }


        /// <summary>
        ///     Try deserialize a string to object
        /// </summary>
        public static bool TryDeserialize<T>(
            string data,
            out T value,
            string contentType = ContentEnum.JSON)
            where T : class
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                value = null;
                return false;
            }

            value = Deserialize<T>(data, contentType);
            return value != null;
        }


        /// <summary>
        ///     Clone an object
        /// </summary>
        public static T Clone<T>(object data) where T : class
        {
            return Deserialize<T>(Serialize(data));
        }


        public static IList Cast(IList listItems, Type type)
        {
            Type listType = typeof(List<>).MakeGenericType(type);
            IList listResult = (IList)Activator.CreateInstance(listType);

            foreach (object item in listItems)
            {
                listResult.Add(item);
            }

            return listResult;
        }


        public static List<T> Cast<T>(DataTable table)
        {
            List<T> list = new List<T>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(Cast<T>(row));
            }

            return list;
        }


        public static T Cast<T>(DataRow row)
        {
            Type type = typeof(T);
            T instance = (T)Activator.CreateInstance(type);

            foreach (DataColumn column in row.Table.Columns)
            {
                string fieldName = column.ColumnName;
                object fieldValue = row[fieldName];
                Type fieldType = fieldValue.GetType();

                // Set Property Value
                PropertyInfo propertyInfo = type.GetProperty(fieldName);
                if (propertyInfo != null)
                {
                    if (TryConvert(fieldType, propertyInfo.PropertyType, ref fieldValue))
                    {
                        propertyInfo.SetValue(instance, fieldValue);
                    }

                    continue;
                }

                // Set Field Value
                FieldInfo fieldInfo = type.GetField(fieldName);
                if (fieldInfo != null
                    && TryConvert(fieldType, fieldInfo.FieldType, ref fieldValue))
                {
                    fieldInfo.SetValue(instance, fieldValue);
                }
            }

            return instance;
        }


        public static bool TryConvert(Type source, Type target, ref object value)
        {
            try
            {
                if (source != target)
                {
                    value = Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static T TryConvert<T>(object content) where T : class
        {
            string json = Serialize(content);
            return Deserialize<T>(json);
        }

        public static T1 TryConvert<T1, T2>(T2 value)
            where T1 : class
            where T2 : class
        {
            Type sourceType = typeof(T2);
            Type destinationType = typeof(T1);
            T1 instance = (T1)Activator.CreateInstance(destinationType);

            foreach (FieldInfo sourceFieldInfo in sourceType.GetFields())
            {
                FieldInfo destinationFieldInfo = destinationType.GetField(sourceFieldInfo.Name);
                if (destinationFieldInfo == null)
                {
                    continue;
                }

                object fieldValue = sourceFieldInfo.GetValue(value);
                if (TryConvert(sourceFieldInfo.FieldType, destinationFieldInfo.FieldType, ref fieldValue))
                {
                    destinationFieldInfo.SetValue(instance, fieldValue);
                }
            }

            foreach (PropertyInfo sourcePropertyInfo in sourceType.GetProperties())
            {
                PropertyInfo destinationPropertyInfo = destinationType.GetProperty(sourcePropertyInfo.Name);
                if (destinationPropertyInfo == null)
                {
                    continue;
                }

                object propertyValue = sourcePropertyInfo.GetValue(value);
                if (TryConvert(sourcePropertyInfo.PropertyType, destinationPropertyInfo.PropertyType, ref propertyValue))
                {
                    destinationPropertyInfo.SetValue(instance, propertyValue);
                }
            }

            return instance;
        }

        public static bool ToBoolean(string value)
        {
            bool.TryParse(value, out bool result);
            return result;
        }

        public static decimal ToDecimal(string value)
        {
            ToDecimal(value, out decimal result);
            return result;
        }


        public static bool ToDecimal(string value, out decimal result)
        {
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
        }


        public static string ToString(object value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            Type type = value.GetType();
            if (type == typeof(decimal))
            {
                return ToString((decimal)value);
            }

            if (type == typeof(bool))
            {
                return ToString((bool)value);
            }

            return value + string.Empty;
        }


        public static string ToString(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }


        public static string ToString(bool value)
        {
            return value ? bool.TrueString : bool.FalseString;
        }

        public static string EncodeHtml(string value)
        {
            return HttpUtility.HtmlEncode(value);
        }

        public static string DecodeHtml(string value)
        {
            return HttpUtility.HtmlDecode(value);
        }

        public static string EscapeJSON(string value)
        {
            return value
                .Replace(Environment.NewLine, "\\r\\n")
                .Replace("\"", "\\\"");
        }


        public static MemoryStream SerializeToStream(object data)
        {
            MemoryStream stream = new MemoryStream();
            IFormatter formatter = new BinaryFormatter();
            formatter.Serialize(stream, data);
            return stream;
        }


        public static T DeserializeFromStream<T>(MemoryStream stream) where T : class
        {
            IFormatter formatter = new BinaryFormatter();
            stream.Seek(0, SeekOrigin.Begin);
            T value = formatter.Deserialize(stream) as T;
            return value;
        }

        public static bool IsMatch(string value, string pattern)
        {
            return new Regex(pattern).IsMatch(value);
        }

        public static bool IsIPAddress(string value)
        {
            return IsMatch(value, PatternEnum.IPAddress);
        }

        public static bool IsInvalidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true;
            }

            return Regex.Match(email,
                @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                RegexOptions.IgnoreCase).Success == false;
        }

        public static bool IsInvalidPhoneNumber(string value, bool isTelephone = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            int length = value.Trim().Length;
            if (isTelephone &&
                length == 11)
            {
                return Regex.Match(value, "^[0-9]{11}$").Success == false;
            }

            string pattern = @"^(03[23456789]|05[2689]|07[06789]|08[12345689]|09[012346789])([0-9]{7})$";
            return Regex.Match(value, pattern).Success == false;
        }

        public static bool IsInvalidReferencePhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            string pattern = @"^(03[23456789]|05[2689]|07[06789]|08[123456789]|09[012346789])([0-9]{7})$";
            return Regex.Match(value, pattern).Success == false;
        }

        public static string FormatPhoneNumber(string value)
        {
            string result = value + string.Empty;
            if (result.StartsWith("84"))
            {
                result = "0" + result.Substring(2);
            }

            return result;
        }

        public static bool IsLink(string value)
        {
            return string.IsNullOrWhiteSpace(value) == false &&
                   value.Length > 7 &&
                   value.StartsWith("http", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }

        public static bool IsInvalidIdentityNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                IsDigit(value) == false)
            {
                return true;
            }

            return value.Length != 9 &&
                   value.Length != 12;
        }

        /// <summary>
        /// Gets the currency amount base on currency code.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="currencyCode">The currency code.</param>
        /// <returns>
        ///     the currency amount as decimal
        /// </returns>
        public static decimal GetCurrencyAmount(string amount, string currencyCode = CurrencyEnum.VND)
        {
            if (string.IsNullOrWhiteSpace(amount) ||
                amount.Length < 2 ||
                decimal.TryParse(amount, out decimal _) == false)
            {
                return 0;
            }

            switch (currencyCode)
            {
                case CurrencyEnum.VND:
                    amount = amount.Remove(amount.Length - 2);
                    return decimal.Parse(amount);

                default:
                    return decimal.Parse(amount) / 100;
            }
        }

        /// <summary>
        ///     Gets the <c>DateTime</c> from string.
        /// </summary>
        /// <param name="value">The date time value.</param>
        /// <returns>
        ///     <c>DateTime</c> of string value.
        /// </returns>
        public static DateTime GetDate(string value)
        {
            GetDate(value, out DateTime date);
            return date;
        }

        public static bool GetDate(string value, out DateTime date)
        {
            bool isDateFormat = value.Length == PatternEnum.Date.Length;
            bool result = DateTime.TryParseExact(
                value,
                isDateFormat ? PatternEnum.Date : PatternEnum.DateTime,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);

            return result;
        }

        public static List<T> ImportExcel<T>(
            Stream stream,
            int rowHeader = 1,
            bool isSupportCustomName = false) where T : class
        {
            Type type = typeof(T);
            List<T> listResult = new List<T>();
            ExcelPackage package = new ExcelPackage(stream);
            ExcelWorksheet workSheet = package.Workbook.Worksheets.First();

            int totalColumns = workSheet.Dimension.End.Column;
            int totalRows = workSheet.Dimension.End.Row;
            if (rowHeader >= totalRows)
            {
                return listResult;
            }

            List<string> listFields = workSheet
                .Cells[rowHeader, 1, rowHeader, totalColumns]
                .Select(cell => cell.Text).ToList();

            for (int rowNumber = rowHeader + 1; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
            {
                // Avoid Blank Rows
                if (workSheet.Cells[rowNumber, 1].Value == null)
                {
                    continue;
                }

                ExcelRange row = workSheet.Cells[rowNumber, 1, rowNumber, totalColumns];
                T instance = (T)Activator.CreateInstance(type);
                List<object> listData = new List<object>();

                for (int columnNumber = 1; columnNumber <= totalColumns; columnNumber++)
                {
                    listData.Add(row[rowNumber, columnNumber].Value);
                }

                for (int i = 0; i < listFields.Count; i++)
                {
                    string fieldName = listFields[i];
                    if (string.IsNullOrWhiteSpace(fieldName))
                    {
                        continue;
                    }

                    object fieldValue = listData[i];
                    Type fieldType = fieldValue == null ? typeof(string) : fieldValue.GetType();

                    // Remove space
                    if (fieldType == typeof(string))
                    {
                        fieldValue = (fieldValue + string.Empty).Trim();
                    }

                    // Set Property Value
                    PropertyInfo propertyInfo = type.GetProperty(fieldName);
                    if (propertyInfo != null &&
                        propertyInfo.CanWrite &&
                        TryConvert(fieldType, propertyInfo.PropertyType, ref fieldValue))
                    {
                        propertyInfo.SetValue(instance, fieldValue);
                    }

                    // Set Field Value
                    FieldInfo fieldInfo = type.GetField(fieldName);
                    if (fieldInfo != null &&
                        fieldInfo.IsPublic &&
                        TryConvert(fieldType, fieldInfo.FieldType, ref fieldValue))
                    {
                        fieldInfo.SetValue(instance, fieldValue);
                    }

                    // Find Property by DataMember Attribute
                    if (isSupportCustomName)
                    {
                        string customName = fieldName.Replace("\n", string.Empty);
                        propertyInfo = type
                            .GetProperties()
                            .FirstOrDefault(item =>
                                item.HasAttribute<DataMemberAttribute>() &&
                                item.GetCustomAttribute<DataMemberAttribute>().Name == customName);

                        if (propertyInfo != null &&
                            propertyInfo.CanWrite &&
                            TryConvert(fieldType, propertyInfo.PropertyType, ref fieldValue))
                        {
                            propertyInfo.SetValue(instance, fieldValue);
                        }
                    }
                }

                listResult.Add(instance);
            }

            // Clean Up & Return
            stream.Dispose();
            return listResult;
        }

        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable result = new DataTable();
            if (items.Count == 0)
            {
                return result;
            }

            Type type = typeof(T);
            InsensitiveList listColumn = new InsensitiveList();
            foreach (PropertyInfo property in type.Properties())
            {
                if (property.CanRead == false)
                {
                    continue;
                }

                string column = property.Name;
                listColumn.Add(column);
                result.Columns.Add(column, typeof(string));
            }

            foreach (T item in items)
            {
                DataRow row = result.NewRow();
                foreach (string column in listColumn)
                {
                    object value = type.GetProperty(column)?.GetValue(item);
                    row[column] = value;
                }

                result.Rows.Add(row);
            }

            return result;
        }

        public static byte[] ExportToExcel(DataTable dtResult, string sheetName = null)
        {
            if (dtResult == null)
            {
                return new byte[0];
            }

            // Prevent empty rows => cause blank excel
            if (dtResult.Rows.Count == 0)
            {
                dtResult.Rows.Add(dtResult.NewRow());
            }

            using (ExcelPackage package = new ExcelPackage())
            using (ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(sheetName ?? "Sheet"))
            using (ExcelRangeBase excelRange =
                worksheet.Cells["A1"].LoadFromDataTable(dtResult, true, TableStyles.Medium2))
            {
                excelRange?.AutoFitColumns();
                package.Workbook.Properties.Author = "VietCredit";
                package.Workbook.Properties.Created = DateTime.Now;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    package.SaveAs(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        }

        public static byte[] ExportToExcel(
            DataTable dtResult,
            byte[] template,
            bool printHeader = true,
            string startCell = "A1")
        {
            if (dtResult == null ||
                template.Length == 0)
            {
                return new byte[0];
            }

            // Prevent empty rows => cause blank excel
            if (dtResult.Rows.Count == 0)
            {
                dtResult.Rows.Add(dtResult.NewRow());
            }

            using (MemoryStream stream = new MemoryStream(template))
            using (ExcelPackage package = new ExcelPackage(stream))
            using (ExcelWorksheet worksheet = package.Workbook.Worksheets.First())
            using (ExcelRangeBase excelRange =
                worksheet.Cells[startCell].LoadFromDataTable(dtResult, printHeader, TableStyles.Medium2))
            {
                excelRange?.AutoFitColumns();
                package.Workbook.Properties.Author = "VietCredit";
                package.Workbook.Properties.Created = DateTime.Now;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    package.SaveAs(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        }

        public static byte[] ExportToPdf(byte[] bytes)
        {
            using (MemoryStream memoryStream = new MemoryStream(bytes))
            {
                Document document = new Document(memoryStream);
                using (MemoryStream outStream = new MemoryStream())
                {
                    document.Save(outStream, SaveFormat.Pdf);
                    return outStream.ToArray();
                }
            }
        }

        public static byte[] ExportToPdf(params Image[] images)
        {
            Document document = new Document();
            DocumentBuilder builder = new DocumentBuilder(document);

            foreach (Image image in images)
            {
                builder.InsertImage(image);
            }

            using (MemoryStream outStream = new MemoryStream())
            {
                document.Save(outStream, SaveFormat.Pdf);
                return outStream.ToArray();
            }
        }

        public static bool ContainText(string text, params string[] sources)
        {
            string value = RemoveUnicode(text).ToLower();
            return ContainValue(value, sources);
        }

        public static bool ContainValue(string value, params string[] sources)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                string source = RemoveUnicode(sources[i]).ToLower();

                if (source.Contains(value))
                {
                    return true;
                }
            }

            return false;
        }

        public static int CalculateAge(DateTime birthDay)
        {
            DateTime today = DateTime.Today;

            // Calculate the age.
            int age = today.Year - birthDay.Year;

            // Go back to the year the person was born in case of a leap year
            if (birthDay.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public static string GetEmbossingName(string value, int maxLength = 19)
        {
            value = GetASCIIData(value, PatternEnum.DataType.Name);
            if (value.Length <= maxLength)
            {
                return value;
            }

            string[] array = value.Split(' ');
            if (array.Length == 1)
            {
                value = ExtractRight(value, maxLength);
            }
            else
            {
                // Keep the First and Last word
                int length = value.Length;
                for (int i = 1; i < array.Length - 1; i++)
                {
                    length -= array[i].Length - 1;
                    array[i] = array[i][0].ToString();

                    if (length <= maxLength)
                    {
                        break;
                    }
                }
                value = string.Join(CharacterEnum.Space, array);
                if (value.Length > maxLength)
                {
                    value = ExtractRight(value, maxLength);
                }
            }
            return value;
        }

        public static string Minimize(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.Empty;
            }

            content = content.Replace(Environment.NewLine, string.Empty).Replace(CharacterEnum.Tab, string.Empty);
            return Regex.Replace(content, @"\s+", " ").Replace("> <", "><");
        }

        public static void SetTimeout(Action action, int milliseconds)
        {
            Task.Run(async () =>
            {
                await Task.Delay(milliseconds);
                action.Invoke();
            });
        }

        public static byte[] Download(string url)
        {
            byte[] bytes = new byte[0];
            try
            {
                WebClient client = new WebClient();
                bytes = client.DownloadData(url);
            }
            catch (Exception exception)
            {
                exception.Data.Add("URL", url);
                Log(exception);
            }

            return bytes;
        }

        public static bool SaveFile(string folderPath, string fileName, byte[] bytes)
        {
            try
            {
                string filePath = $"{folderPath}/{fileName}";
                if (CreateFolder(folderPath))
                {
                    File.WriteAllBytes(filePath, bytes);
                    return true;
                }
            }
            catch (Exception exception)
            {
                Log(exception);
            }

            return false;
        }

        public static string GetFileExtension(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            string extension = Path.GetExtension(path);
            return extension.Split('?')[0];
        }

        public static object GetPropertyValue(object item, string propertyName)
        {
            Type type = item.GetType();
            return type.GetProperty(propertyName)?.GetValue(item);
        }

        public static bool IsHasUnicodeCharacter(string value)
        {
            const int maxAnsiCode = 255;
            return value.Any(c => c > maxAnsiCode);
        }

        public static string RemoveEmoticons(string text)
        {
            return Regex.Replace(text, @"\p{Cs}", "");
        }

        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        public static string GeneratorJWTAccessToken(string secretKey, Claim[] claimList, DateTime expireTokenTime, string algorithm)
        {
            if (string.IsNullOrWhiteSpace(algorithm))
            {
                algorithm = SecurityAlgorithms.HmacSha256;
            }

            SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.Default.GetBytes(secretKey));
            SigningCredentials signingCredential = new SigningCredentials(signingKey, algorithm);

            JwtSecurityToken jwtSecurity = new JwtSecurityToken(
                claims: claimList,
                expires: expireTokenTime,
                signingCredentials: signingCredential
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurity);
        }

        public static T[] ToArray<T>(this string source, params string[] separators)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new T[] { };
            }

            return source.Split(separators, StringSplitOptions.RemoveEmptyEntries) as T[];
        }



        public static bool GetPrintContent(
            byte[] template,
            Dictionary<string, string> parameters, Dictionary<string, string> symbols, out byte[] filePdf, out byte[] fileJpeg)
        {
            try
            {
                fileJpeg = new byte[0];
                filePdf = new byte[0];
                FindReplaceOptions parameterOptions = new FindReplaceOptions();
                parameterOptions.MatchCase = true;
                parameterOptions.FindWholeWordsOnly = true;

                FindReplaceOptions symbolOptions = new FindReplaceOptions();
                symbolOptions.ApplyFont.Name = "Wingdings";
                symbolOptions.MatchCase = true;
                symbolOptions.FindWholeWordsOnly = true;
                using (MemoryStream memoryStream = new MemoryStream(template))
                {
                    Document document = new Document(memoryStream);

                    // Attach Image from disk
                    NodeCollection shapeCollection = document.GetChildNodes(NodeType.Shape, true);
                    foreach (Shape shape in shapeCollection)
                    {
                        string fileName = shape.AlternativeText;
                        if (shape.ShapeType != ShapeType.Image
                            || parameters.ContainsKey(fileName) == false)
                        {
                            continue;
                        }

                        string filePath = parameters[fileName];
                        Image image = ImageBusiness.GetImageFromFile(filePath);
                        if (image != null)
                        {
                            shape.ImageData.SetImage(image);
                        }
                    }

                    // Replace with Parameters
                    if (parameterOptions == null)
                    {
                        parameterOptions = new FindReplaceOptions();
                        parameterOptions.MatchCase = true;
                        parameterOptions.FindWholeWordsOnly = true;
                    }
                    foreach (KeyValuePair<string, string> pair in parameters)
                    {
                        document.Range.Replace("@" + pair.Key, pair.Value ?? string.Empty, parameterOptions);
                    }

                    //Replace with Symbols
                    if (symbols != null && symbolOptions != null)
                    {
                        foreach (KeyValuePair<string, string> pair in symbols)
                        {
                            document.Range.Replace("@" + pair.Key, pair.Value ?? string.Empty, symbolOptions);
                        }
                    }

                    using (MemoryStream outStream = new MemoryStream())
                    {
                        document.Save(outStream, SaveFormat.Pdf);
                        filePdf = outStream.ToArray();
                    }
                    //var options = new ImageSaveOptions(SaveFormat.Jpeg)
                    //{
                    //    PageCount = document.PageCount,
                    //};
                    //MemoryStream mergedStream = new MemoryStream();
                    //using (MemoryStream outStream = new MemoryStream())
                    //{
                    //    for (int i = 0; i < document.PageCount; i++)
                    //    {
                    //        options.PageIndex = i;
                    //        document.Save(outStream, SaveFormat.Jpeg);
                    //        outStream.Position = 0;
                    //        outStream.CopyTo(mergedStream);
                    //    }
                    //    //document.Save(outStream, options);
                    //    //mergedStream.Seek(0, SeekOrigin.Begin);
                    //    fileJpeg = mergedStream.ToArray();
                    //}
                    return true;
                }
            }
            catch (Exception)
            {
                fileJpeg = new byte[0];
                filePdf = new byte[0];
                return false;
            }
        }

        private static string ReadThreeNumber(long threeNumber)
        {
            string result = "";
            long hundred = threeNumber / 100;
            long dozen = (threeNumber % 100) / 10;
            long unit = threeNumber % 10;

            if (hundred == 0 && dozen == 0 && unit == 0)
                return "";

            result += Digit[hundred] + Ext[5];

            if (dozen == 0 && unit != 0)
                result += Ext[0];

            if (dozen != 0 && dozen != 1)
            {
                result += Digit[dozen] + Ext[3];

                if (dozen == 0 && unit != 0)
                    result += Ext[0];
            }

            if (dozen == 1)
                result += Ext[4];

            switch (unit)
            {
                case 1:
                    if (dozen != 0 && dozen != 1)
                    {
                        result += Ext[1];
                    }
                    else
                    {
                        result += Digit[unit];
                    }

                    break;
                case 5:
                    if (dozen == 0)
                    {
                        result += Digit[unit];
                    }
                    else
                    {
                        result += Ext[2];
                    }

                    break;
                default:
                    if (unit != 0)
                    {
                        result += Digit[unit];
                    }

                    break;
            }

            return result;
        }

        public static string NumberToWordsVn(string inputNumber)
        {

            bool isNegative = false;

            if (!long.TryParse(inputNumber, out long number))
            {
                return "Số tiền âm !";
            }

            long[] location = new long[6];
            string result = "";
            if (number < 0)
            {
                return "Số tiền âm !";
            }

            if (number == 0)
            {
                return "Không đồng !";
            }

            if (number > 8999999999999999)
            {
                return "Số quá lớn!";
            }

            location[5] = number / 1000000000000000;
            number -= location[5] * 1000000000000000;

            location[4] = number / 1000000000000;
            number -= location[4] * 1000000000000;

            location[3] = number / 1000000000;
            number -= location[3] * 1000000000;

            location[2] = number / 1000000;
            location[1] = (number % 1000000) / 1000;
            location[0] = number % 1000;


            int times;
            if (location[5] > 0)
            {
                times = 5;
            }
            else if (location[4] > 0)
            {
                times = 4;
            }
            else if (location[3] > 0)
            {
                times = 3;
            }
            else if (location[2] > 0)
            {
                times = 2;
            }
            else if (location[1] > 0)
            {
                times = 1;
            }
            else
            {
                times = 0;
            }

            for (int i = times; i >= 0; i--)
            {
                string tmp = ReadThreeNumber(location[i]);
                if (i == times && tmp.StartsWith(Digit[0]))
                {
                    tmp = tmp.Replace(Digit[0], "").Replace(Ext[0], "").Replace(Ext[5], "");
                }

                result += tmp;

                if (location[i] > 0 || (location[i] == 0 && i == 3))
                {
                    result += Money[i];
                }

                if ((i > 0 && tmp.Length > 0) || (location[i] == 0 && i == 3))
                {
                    result += " ";
                }
            }

            if (times > 3 && result.Trim().Split(' ').Length <= 5)
            {
                result += Money[3];
            }

            if (result.Substring(result.Length - 1) == ",")
            {
                result = result.Substring(0, result.Length - 1);
            }

            result = result.Substring(0, 1).ToUpper() + result.Substring(1);
            return result + "đồng";
        }

        public static bool HasAnyZeroOrNegative(params int[] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                return false;
            }
            return arr.Any(x => x <= 0);
        }


        public static string ReformatDateString(string dateString, string outputFormat)
        {
            DateTime? parsedDate = ParseFlexibleDate(dateString);

            if (parsedDate.HasValue)
            {
                return parsedDate.Value.ToString(outputFormat, CultureInfo.InvariantCulture);
            }

            return string.Empty;
        }

        private static DateTime? ParseFlexibleDate(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
            {
                return null;
            }

            var formats = new[]
            {
        "yyyyMMdd", "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy",
        "dd-MM-yyyy", "MM/dd/yyyy", "M/d/yyyy"
    };

            if (DateTime.TryParseExact(dateString.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

    }
}