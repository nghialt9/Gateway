using Plugins.PaymentGateway.Enum;
using System.Collections.Generic;

namespace Plugins.PaymentGateway.Models.DebtConversion
{
    public class DebtConversionRequest
    {
        public List<long> Ids { get; set; }
        public DebtConversionTypeEnum Type { get; set; }

    }
}
