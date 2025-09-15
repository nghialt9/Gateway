using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    internal static class PaymentPlanTypeEnum
    {
        public const string SIMULATOR = "SIMULATOR";
        public const string CMS = "CMS";

        public static bool IsValid(string value)
        {
            return new List<string> 
            {
                SIMULATOR,
                CMS,
            }.Contains(value);
        }
    }
}