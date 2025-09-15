using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    public class PaymentPlanResponseData
    {
        public List<PaymentAtMonthData> Payments { get; set; } = new List<PaymentAtMonthData>();
        public double TotalAfter { get; set; }
        public double TotalBefore { get; set; }
        public object InputData { get; set; }
    }

    public class PaymentAtMonthData
    {
        public int Term { get; set; }
        public double Emi { get; set; }
        public bool IsPaid { get; set; }
    }
}
