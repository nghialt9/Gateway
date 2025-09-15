namespace Plugins.ApplicationGateway.Enum
{
    public static class StringeeFieldEnum
    {
        public const string SubmitLoanApp = "submited_app";
        public const string CustomerIDCard = "cus_idcard";
        public const string CustomerPhoneNumber = "cus_phone";
        public const string CustomerUserName = "user_name_id";

        public const string CustomUpdateFlag = "update_custom_fields"; //update ticket custom field value will true.

        /// <summary>
        ///     nguyen nhan that bai: validate failed - ticket status
        /// </summary>
        public const string CustomValidateName = "that-bai-tu-khach-hang";
        public const string CustomValidateValueFailed = "CMOCT4JMQKW";//Verified failed
        public const string CustomValidateValueExpired = "CMOJY3RIDCT";//Expired
       
        //Customer Feedback: hai long/khong hai long
        public const string CustomExperienceName = "danh-gia-trai-nghiem";

        /// <summary>Hài lòng</summary>
        public const string CustomExperienceValueAgree = "CMOPVDJ3F4T";

        /// <summary>Không hài lòng</summary>
        public const string CustomExperienceValueDisagree = "CMOX11T232H";
    }
}