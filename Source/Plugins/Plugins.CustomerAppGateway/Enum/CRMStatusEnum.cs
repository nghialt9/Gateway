using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class CRMStatusEnum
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
}