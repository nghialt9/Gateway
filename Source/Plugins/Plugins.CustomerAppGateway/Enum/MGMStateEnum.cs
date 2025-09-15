using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class MGMStateEnum
    {
        public const string Success = "S00";

        public const string New = "N01";
        public const string Distribution = "D02";
        public const string Inprogress = "I03";
        public const string Failure = "F04";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { Success, "Success" },

            { New, "New" },
            { Distribution, "Distribution" },
            { Inprogress, "Inprogress" },
            { Failure, "Failure" }
        };

        public static string GetDescription(string state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : state;
        }
    }
}