using System.Collections.Generic;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Enums
{
    internal static class MessageTypeEnum
    {
        public const string OneTimePassword = "OTP";
        public const string Notification = "NOTIFICATION";
        public const string ActiveVirtualCard = "ActiveVirtualCard";
        public const string SignEContract = "SignEContract";
        public const string DoActiveCard = "DoActiveCard";

        public const string Notices = "1";
        public const string Transactions = "2";
        public const string Services = "3";
        public const string Promotions = "4";

        public const string Card = "1";
        public const string CashLoan = "2";
        public const string CertificateDeposit = "3";

        private static readonly Dictionary<string, string> StatusMap = new Dictionary<string, string>
        {
            { ActiveVirtualCard, "10511001" },
            { SignEContract, "10511002" },
            { DoActiveCard, "10511003" }
        };

        public static string GetMessageType(string code)
        {
            if (FunctionBase.IsNullOrWhiteSpace(code))
            {
                return "10511002";
            }

            return StatusMap.ContainsKey(code)
                ? StatusMap[code]
                : "10511002";
        }

        private static readonly Dictionary<string, string> StatusDopMap = new Dictionary<string, string>
        {
            { Notices, "Thông báo" },
            { Transactions, "Giao dịch" },
            { Services, "Dịch vụ" },
            { Promotions, "Ưu đãi" }
        };

        public static string GetDopMessageType(string code)
        {
            if (FunctionBase.IsNullOrWhiteSpace(code))
            {
                return "Thông báo";
            }

            return StatusDopMap.ContainsKey(code)
                ? StatusDopMap[code]
                : "Thông báo";
        }
    }
}