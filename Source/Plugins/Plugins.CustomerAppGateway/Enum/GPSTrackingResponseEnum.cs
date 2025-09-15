using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System.Collections.Generic;
using System.Threading;

namespace Plugins.CustomerAppGateway.Enum
{
    internal static class GPSTrackingResponseEnum
    {
        public const int Success = 200;
        public const int BadRequest = 400;
        public const int UnAuthorized = 401;
        public const int AccessForbidden = 403;
        public const int ResourceNotFound = 404;
        public const int ValidationError = 422;
        public const int DeviceTokenNotFound = 424;
        public const int ManyRequest = 429;
        public const int Error500 = 500;
        public const int Error502 = 502;
        public const int Error503 = 503;
        public const int Error504 = 504;
        public const int DBError = 999;
        public const int ExistingRequest = 409;
        public const int RetryExceeded = 410;


        private static readonly Dictionary<int, ResourceLanguageData> DictDescription =
            new Dictionary<int, ResourceLanguageData>
        {
            {
                Success, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Success.")
                    .Add(CultureEnum.Vietnamese, "Thành công.")
            },
            {
                BadRequest, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Format of data is invalid.")
                    .Add(CultureEnum.Vietnamese, "Định đạng dữ liệu không hợp lệ.")
            },
            {
                UnAuthorized, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Access is denied.")
                    .Add(CultureEnum.Vietnamese, "Truy cập bị từ chối")
            },
            {
                AccessForbidden, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Access is forbidden.")
                    .Add(CultureEnum.Vietnamese, "Chưa được cấp quyền truy cập.")
            },
            {
                ResourceNotFound, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Resource not found.")
                    .Add(CultureEnum.Vietnamese, "Không tìm thấy dữ liệu.")
            },
            {
                ValidationError, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Data is invalid.")
                    .Add(CultureEnum.Vietnamese, "Dữ liệu không hợp lệ.")
            },
            {
                ManyRequest, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Unable to access due to many requests at the same time.")
                    .Add(CultureEnum.Vietnamese, "Không thể truy cập do có quá nhiều yêu cầu truy cập cùng lúc.")
            },
            {
                Error500, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Error.")
                    .Add(CultureEnum.Vietnamese, "Lỗi từ nhà cung cấp dịch vụ.")
            },
            {
                Error502, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Error.")
                    .Add(CultureEnum.Vietnamese, "Lỗi từ nhà cung cấp dịch vụ.")
            },
            {
                Error503, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Error.")
                    .Add(CultureEnum.Vietnamese, "Lỗi từ nhà cung cấp dịch vụ.")
            },
            {
                Error504, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Error.")
                    .Add(CultureEnum.Vietnamese, "Lỗi từ nhà cung cấp dịch vụ.")
            },
            {
                RetryExceeded, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Request has exceeded the number of retries.")
                    .Add(CultureEnum.Vietnamese, "Số lần thử lại đã đạt tối đa.")
            },
            {
                DBError, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Has error when processing data.")
                    .Add(CultureEnum.Vietnamese, "Rất tiếc! Có lỗi xảy ra khi xử lý dữ liệu.")
            }
        };


        public static string GetDescription(int responseCode)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            string cultureCode = Thread.CurrentThread.CurrentCulture.Name;
            return resource.Get(cultureCode);
        }

        public static string GetCustomDescription(string responseCode)
        {
            if (responseCode == ResponseEnum.Conflict)
            {
                ResourceLanguageData resource = new ResourceLanguageData()
                    .Add(CultureEnum.English, "Counselor on the way to the meeting point. You don't need to create a new request.")
                    .Add(CultureEnum.Vietnamese, "Nhân viên tư vấn đang trên đường đến điểm hẹn. Bạn không cần tạo yêu cầu mới.");

                string cultureCode = Thread.CurrentThread.CurrentCulture.Name;
                return resource.Get(cultureCode);
            }
            return string.Empty;
        }
    }
}
