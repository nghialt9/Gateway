using System.Collections.Generic;

namespace Plugins.VisionGateway.Enum
{
    internal static class EyeQTechResponseEnum
    {
        // General
        public const string Successful = "0000";
        public const string TokenMissing = "0001";
        public const string TokenInvalid = "0002";
        public const string TokenExpired = "0003";
        public const string TokenExceedUsage = "0004";
        public const string ServiceNotFound = "0005";
        public const string FileInvalid = "0006";
        public const string ServerError = "0007";

        // Face
        public const string NotRegisterYet = "0022";

        // OCR
        public const string InvalidCardFront = "0101";
        public const string InvalidCards = "0102";
        public const string LowQualityBothImages = "0103";
        public const string LowQualityFirstImage = "0104";
        public const string LowQualitySecondImage = "0105";
        public const string LowQualityImage = "0106";
        public const string NotSameType = "0107";
        public const string NotDifferenceSide = "0108";
        public const string InvalidCard = "0109";
        public const string NoCardInImage = "0110";
        public const string TooManyCardInAnImage = "0111";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { Successful, "Truy vấn thành công." },
            { TokenMissing, "Access Token không tồn tại." },
            { TokenInvalid, "Access Token không hợp lệ." },
            { TokenExpired, "Access Token đã hết hạn." },
            { TokenExceedUsage, "Đã đạt đến giới hạn số lần truy vấn trong ngày." },
            { ServiceNotFound, "Sai đường dẫn, kiểm tra lại." },
            { FileInvalid, "Sai định dạng file, thử lại file hợp lệ (png, jpg, jpeg)." },
            { ServerError, "Lỗi server, liên hệ EyeQTech" },

            { NotRegisterYet, "Chưa có thông tin đăng ký." },

            { InvalidCardFront, "Hình ảnh CMND/CCCD mặt trước không hợp lệ." },
            { InvalidCards, "Hình ảnh CMND/CCCD không hợp lệ." },
            { LowQualityBothImages, "Chất lượng ảnh không hợp lệ." },
            { LowQualityFirstImage, "Chất lượng ảnh CMND/CCCD mặt trước không hợp lệ." },
            { LowQualitySecondImage, "Chất lượng ảnh CMND/CCCD mặt sau không hợp lệ." },
            { LowQualityImage, "Chất lượng ảnh không hợp lệ." },
            { NotSameType, "Hình ảnh CMND/CCCD mặt trước và sau không cùng loại." },
            { NotDifferenceSide, "Hình ảnh CMND/CCCD mặt trước và sau giống nhau." },

            { InvalidCard, "Hình ảnh CMND/CCCD không hợp lệ." },
            { NoCardInImage, "Hình ảnh CMND/CCCD không hợp lệ" },
            { TooManyCardInAnImage, "Có nhiều hơn một CMND/CCCD trong hình." }
        };

        public static string GetDescription(string code, string message)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return message;
            }

            return Descriptions.ContainsKey(code) ? Descriptions[code] : message;
        }
    }
}