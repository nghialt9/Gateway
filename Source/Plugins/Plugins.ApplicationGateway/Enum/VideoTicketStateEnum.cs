using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class VideoTicketStateEnum
    {
        /// <summary>
        /// VC local enum state
        /// </summary>
        public const string New = "N01";
        public const string Processing = "P02";

        public const string Success = "S03";
        public const string Failed = "F03";
        
        public const string Closed = "C04";
        public const string Expired = "E05";

        public const string VerificationFailed = "F06";
        public const string TimeOut = "F07";

        //vendor enum --other
        public const string Pending = "P06";

        private static List<string> TicketStateExistInVendorList = new List<string>()
        {
            New,
            Processing,
            Pending,
            Closed
        };

        private static readonly Dictionary<string, int> TicketStateEnumMappingStringeeEnum = new Dictionary<string, int>
        {
            { New, 0 },
            { Processing, 1 },
            { Pending, 2 },
            { Closed, 3 }
        };

        public static bool IsStringeeStatus(string status)
        {
            return TicketStateExistInVendorList.Contains(status);
        }

        public static int GetStringeeStatus(string state)
        {
            if (string.IsNullOrWhiteSpace(state))
            {
                return -1;
            }

            return TicketStateEnumMappingStringeeEnum.ContainsKey(state)
                ? TicketStateEnumMappingStringeeEnum[state]
                : -1;
        }

        private static readonly Dictionary<int, string> VendorStateEnumToVcEnum = new Dictionary<int, string>
        {
            { 0, New },
            { 1, Processing },
            { 2, Pending },
            { 3, Closed }
        };

        //GetTicketStatusName
        public static string GetStatus(int state, string originState)
        {   
            return VendorStateEnumToVcEnum.ContainsKey(state)
                ? VendorStateEnumToVcEnum[state]
                : originState + string.Empty;
        }
    }
}