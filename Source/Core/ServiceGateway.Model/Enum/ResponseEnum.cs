using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Models;

namespace ServiceGateway.Model.Enum
{
    public static class ResponseEnum
    {
        public const string Success = "200";
        public const string Accepted = "202";

        public const string BadRequest = "400";
        public const string Unauthorized = "401";
        public const string Forbidden = "403";
        public const string NotFound = "404";
        public const string MethodNotAllowed = "405";
        public const string Conflict = "409";
        public const string Gone = "410";

        public const string NotAvailable = "420";
        public const string Locked = "423";

        public const string Error = "500";
        public const string NotImplemented = "501";
        public const string ServiceError = "502";
        public const string ServiceUnavailable = "503";
        public const string Timeout = "504";


        private static readonly Dictionary<string, ResourceLanguageData> DictDescription = 
            new Dictionary<string, ResourceLanguageData>
        {
            { 
                Success, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Success")
                    .Add(CultureEnum.Vietnamese, "Thành công")
            },
            {
                Accepted, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Request Is Processing")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu đang được xử lý")
            },


            {
                BadRequest, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Bad Request")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu không hợp lệ")
            },
            {
                Unauthorized, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Unauthorized")
                    .Add(CultureEnum.Vietnamese, "Không xác minh được Client")
            },
            {
                Forbidden, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Request Forbidden")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu bị từ chối")
            },
            {
                NotFound, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Data Not Found")
                    .Add(CultureEnum.Vietnamese, "Không tìm thấy dữ liệu")
            },
            {
                MethodNotAllowed, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Function Not Allowed")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu không được phép thực hiện")
            },
            {
                Conflict, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Duplicate Request")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu bị từ chối do trùng lắp")
            },
            {
                Gone, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Session Expired")
                    .Add(CultureEnum.Vietnamese, "Phiên đăng nhập đã hết hạn, Vui lòng đăng nhập lại.")
            },


            {
                NotAvailable, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Resource Not Available")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu không thỏa điều kiện")
            },

            {
                Locked, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Resource Is Locked")
                    .Add(CultureEnum.Vietnamese, "Tài nguyên yêu cầu đã bị khóa")
            },


            {
                Error, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Internal Server Error")
                    .Add(CultureEnum.Vietnamese, "Lỗi hệ thống")
            },
            {
                NotImplemented, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Service Not Implemented")
                    .Add(CultureEnum.Vietnamese, "Dịch vụ yêu cầu chưa được triển khai")
            },
            {
                ServiceError, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Error")
                    .Add(CultureEnum.Vietnamese, "Lỗi từ nhà cung cấp dịch vụ")
            },
            {
                ServiceUnavailable, new ResourceLanguageData()
                    .Add(CultureEnum.English, "External Service Unavailable")
                    .Add(CultureEnum.Vietnamese, "Không thể kết nối đến nhà cung cấp dịch vụ")
            },
            {
                Timeout, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Request Timeout")
                    .Add(CultureEnum.Vietnamese, "Yêu cầu quá thời gian chờ")
            }
        };


        public static string GetDescription(string responseCode, string cultureCode = null)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            cultureCode = string.IsNullOrWhiteSpace(cultureCode)
                ? Thread.CurrentThread.CurrentCulture.Name
                : cultureCode;

            return resource.Get(cultureCode);
        }
    }
}