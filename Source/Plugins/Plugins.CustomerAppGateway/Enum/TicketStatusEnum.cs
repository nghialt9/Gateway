using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public class TicketStatusEnum
    {
        public const string New = "N00";
        public const string SendBack = "S02";
        public const string Done = "D03";
        public const string Failure = "F04";
        public const string FailureAuto = "F05";

        private static readonly Dictionary<string, string> StatusMap = new Dictionary<string, string>
        {
            {  New, CRMStatusEnum.InProgress },
            {  SendBack, CRMStatusEnum.SendBack },
            {  Done, CRMStatusEnum.Approve },
            {  Failure, CRMStatusEnum.Reject },
            {  FailureAuto, CRMStatusEnum.AutoReject }
        };

        public static string GetCRMStatus(string code)
        {
            return StatusMap.ContainsKey(code)
                ? StatusMap[code]
                : code;
        }
    }
}