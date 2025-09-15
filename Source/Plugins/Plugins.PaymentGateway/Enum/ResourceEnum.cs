namespace Plugins.PaymentGateway.Enum
{
    internal static class ResourceEnum
    {
        public const string InvalidOutStanding = "Khách hàng không có dư nợ";
        public const string InvalidOutMoney = "Khách hàng không có số dư";
        public const string InvalidTransactionAmount = "Số tiền thanh toán không được phép nhỏ hơn {0} hoặc không được vượt quá {1}";
        public const string InvalidLimit = "Số tiền thanh toán vượt hạn mức thẻ";
        public const string InvalidTransactionTimes = "Số lần thanh toán vượt quá quy định trong ngày";
        public const string InvalidTransactionsInHour = "Số lần thanh toán vượt quá {0} giao dịch trong {1} giờ";

        public const string DuplicateTransaction = "Hệ thống đã ghi nhận và đang xử lý giao dịch";
        public const string NotFoundTransaction = "Không tìm thấy giao dịch trong hệ thống";
        public const string CompleteTransaction = "Giao dịch đã được xứ lý";
        public const string WrongTransactionAmount = "Số tiền giao dịch không chính xác";

        public const string TooManyPendingTransactions =
            "Giao dịch trước đó của bạn đang chờ xác nhận, vui lòng hoàn tất hoặc thao tác lại sau {0} phút";

        public const string PaymentChannelMaintenance = "Kênh giao dịch đang bảo trì";
    }
}