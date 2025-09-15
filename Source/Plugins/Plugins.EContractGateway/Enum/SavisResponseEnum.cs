using System.Collections.Generic;
using System.Net;

namespace Plugins.EContractGateway.Enum
{
    internal static class SavisResponseEnum
    {
        public const string Success = "200";
        public const string BadRequest = "400";
        public const string NotFound = "404";
        public const string RequestInProcess = "409";
        public const string Error = "500";
        public const string ClientBadRequest = "4xx";
        public const string ServerError = "5xx";
        public const string Unknown = "";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { Success, "Thành công." },
            { BadRequest, "Sai định dạng dữ liệu đầu vào." },
            { NotFound, "Không tìm thấy dữ liệu." },
            { RequestInProcess, "Dữ liệu đã tồn tại." },
            { Error, "Thất bại." },
            { ClientBadRequest, "Lỗi do sai thông tin từ phía đơn vị kết nối." },
            { ServerError, "Lỗi do thông tin từ server eContract." },
            { Unknown, "Lỗi không xác định." }
        };

        public static string GetDescription(this int code)
        {
            string key = code.ToString();
            if (Descriptions.ContainsKey(key))
            {
                return Descriptions[key];
            }

            if (code >= (int)HttpStatusCode.InternalServerError)
            {
                return Descriptions[ServerError];
            }

            if (code >= (int)HttpStatusCode.BadRequest)
            {
                return Descriptions[ClientBadRequest];
            }

            return Descriptions[Unknown];
        }
    }
}