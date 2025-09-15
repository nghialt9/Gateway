using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class CardTypeEnum
    {
        public const string OnlineNormal = "OLEXPRESSCARD";
        public const string OnlineStudent = "OLSTUDENTCARD";
        public const string KBank = "KBECOCARD";
        public const string OmniStudentCard = "OMNISTUDENTCARD";
        public const string OmniLiteCard = "LITECARD_DX";
        public const string StateCard = "StateCard";
        public const string SalaryCard = "SALACARD";
        public const string TiktokCard = "TIKTOKCARD";

        public const string Id7041 = "7041";
        public const string Id7042 = "7042";
        public const string Id7047 = "7047";
        public const string Id7048 = "7048";

        public const string PhysicalCard = "PhysicalCard";
        public const string VirtualCard = "VirtualCard";

        public const string Active = "Active";
        public const string ATMActive = "ATMActive";
        public const string POSActive = "POSActive";
        public const string InActive = "InActive";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { Id7041, PhysicalCard },
            { Id7042, PhysicalCard },
            { Id7047, PhysicalCard },
            { Id7048, VirtualCard }
        };

        public static string GetDescription(string state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : PhysicalCard;
        }

    }
}