using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class SourceTypeEnum
    {
        public const int Mobile = 0;
        public const int Web = 1;
        public const int CustomerMobile = 2;
        public const int TinApp = 3;
        public const int NewApp = 4;
        public const int Dop = 5;

        private static readonly Dictionary<int, string> DescriptionDictionary = new Dictionary<int, string>
        {
            { Mobile, "VCAS" },
            { Web, "WEB" },
            { CustomerMobile, "VAPP" },
            { TinApp, "TINAPP" },
            { NewApp, "NEWAPP" },
            { Dop, "DOP" },
        };

        public static string GetDescription(int state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : "NEWAPP";
        }
    }
}
