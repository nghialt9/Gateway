using System.Collections.Generic;

namespace Plugins.CreditVerificationGateway.Enums
{
    public static class PartnerEnum
    {
        public const string VEGA = "VEGA";
        public const string SVGW = "SVGW";

        public static bool IsValid(string partner)
        {
            List<string> partners = new List<string>
            {
                VEGA,
                SVGW,
            };

            return partners.Contains(partner);
        }
    }
}
