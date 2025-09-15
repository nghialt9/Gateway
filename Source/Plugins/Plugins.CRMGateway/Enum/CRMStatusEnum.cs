using System.Collections.Generic;

namespace Plugins.CRMGateway.Enum
{
    public class CRMStatusEnum
    {
        public const string InProgress = "Đang thẩm định";
        public const string SendBack = "Bổ sung thông tin";
        public const string Approve = "Phê duyệt";
        public const string Reject = "Từ chối";
        public const string AutoReject = "Từ chối (Tự động)";

        private static readonly Dictionary<string, string> StatusMap = new Dictionary<string, string>
        {
            { InProgress, TicketStatusEnum.New },
            { SendBack,TicketStatusEnum.SendBack },
            { Approve, TicketStatusEnum.Done },
            { Reject, TicketStatusEnum.Failure },
            { AutoReject, TicketStatusEnum.FailureAuto }
    };

        public static string GetStatus(string code)
        {
            return StatusMap.ContainsKey(code)
                ? StatusMap[code]
                : code;
        }
    }

    public class CRMStatusCodeEnum
    {
        public const string New = "N00";
        public const string SendBack = "S02";
        public const string Done03 = "D03";
        public const string Failure = "F04";
    }

    public class CRMSSubjectEnum
    {
        public const string OTP = "OTP";
        public const string FrontCCCD = "FrontCCCD";
        public const string BackCCCD = "BackCCCD";
        public const string Selfie = "Selfie";
        public const string OCR = "OCR";
    }

    public class CRMFieldDetailEnum
    {
        public const string Success = "Success";
        public const string Fail = "Fail";
    }
}