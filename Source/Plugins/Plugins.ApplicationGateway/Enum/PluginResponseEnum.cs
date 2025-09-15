using System.Collections.Generic;
using System.Threading;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ApplicationGateway.Enums
{
    internal static class PluginResponseEnum
    {
        public const string OTPWrong = "460";
        public const string OTPCancel = "461";
        public const string OTPExpire = "462";
        public const string OTPLock = "463";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { OTPWrong, "OTP is not correct" },
            { OTPCancel, "OTP has been canceled because wrong many times" },
            { OTPExpire, "OTP is not exist or has been expired" },
            { OTPLock, "OTP is temporary locked due to many request recently" }
        };

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
            {
                {
                    OTPWrong, new ResourceLanguageData()
                        .Add(CultureEnum.English, "OTP is not correct")
                        .Add(CultureEnum.Vietnamese, "Mã xác thực không chính xác")
                },
                {
                    OTPCancel, new ResourceLanguageData()
                        .Add(CultureEnum.English, "OTP has been canceled because wrong many times")
                        .Add(CultureEnum.Vietnamese, "Mã xác thực đã bị hủy do nhập sai nhiều lần liên tiếp")
                },
                {
                    OTPExpire, new ResourceLanguageData()
                        .Add(CultureEnum.English, "OTP is not exist or has been expired")
                        .Add(CultureEnum.Vietnamese, "Mã xác thực không tồn tại hoặc đã hết hạn")
                },
                {
                    OTPLock, new ResourceLanguageData()
                        .Add(CultureEnum.English, "OTP is temporary locked due to many request recently. Please retry after 30 minutes.")
                        .Add(CultureEnum.Vietnamese, "Mã xác thực đang tạm khóa do yêu cầu nhiều lần liên tiếp. Vui lòng lấy lại mã xác thực mới sau 30 phút.")
                }
            };

        public static string GetDescription(string responseCode)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            string cultureCode = Thread.CurrentThread.CurrentCulture.Name;
            return resource.Get(cultureCode);
        }
    }
}