using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class SourceTypeEnum
    {
        public const int Mobile = 0;
        public const int Web = 1;
        public const int CustomerMobile = 2;
        public const int TinApp = 3;

        private static readonly Dictionary<int, string> DescriptionDictionary = new Dictionary<int, string>
        {
            { Mobile, "VCAS" },
            { Web, "WEB" },
            { CustomerMobile, "VAPP" },
            { TinApp, "TINAPP" }
        };

        public static string GetDescription(int state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : "TINAPP";
        }
    }
}
