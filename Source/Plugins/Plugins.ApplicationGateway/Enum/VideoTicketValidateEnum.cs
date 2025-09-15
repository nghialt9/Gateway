namespace Plugins.ApplicationGateway.Enum
{
    public static class VideoTicketValidateEnum
    {
        public const string TicketInvalid = "TicketInvalid";
        public const string PhoneNumberNotMatch = "CustomerPhoneNumberNotMatch";
        public const string CodeNotMatch = "CustomerCodeNotMatch";
        public const string CustomerReject = "CustomerReject";

        ///message
        public const string TicketInvalidMessage = "Mã Code của bạn đã hết hiệu lực|Chúng tôi sẽ liên hệ lại với bạn sớm nhất.\nVui lòng kiểm tra SMS thường xuyên!\nVietCredit xin cảm ơn!";
        public const string CustomerRejectMessage = "VietCredit sẽ liên hệ với bạn sau|Cảm ơn bạn đã sử dụng dịch vụ của chúng tôi!";
        public const string PhoneNumberNotMatchMessage = "Số điện thoại bạn nhập không\nchính xác, vui lòng thử lại.\nBạn còn {0} lượt để nhập Số điện thoại";
        public const string CodeNotMatchMessage = "Mã code không chính xác,\nvui lòng thử lại.\nBạn còn {0} lượt để nhập Mã Code";
        public const string CustomerFeedbackMessage = "VietCredit cảm ơn bạn đã sử dụng dịch vụ của chúng tôi.";
    }
}