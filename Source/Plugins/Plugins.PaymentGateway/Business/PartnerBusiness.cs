using System.Collections.Generic;

using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Providers;

using ServiceGateway.Core.Global;

namespace Plugins.PaymentGateway.Business
{
    public static class PartnerBusiness
    {
        public static List<PartnerData> GetPartners()
        {
            return PartnerContext.GetPartners();
        }

        public static bool GetPartner(string code, out PartnerData partner)
        {
            partner = CacheBase.Receive<PartnerData>(code);
            return partner != null;
        }

        public static string GetPartnerKey(string paymentType, string terminalCode)
        {
            return $"{paymentType}_{terminalCode}";
        }
    }
}
