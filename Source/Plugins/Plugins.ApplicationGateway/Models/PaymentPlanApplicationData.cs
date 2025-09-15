using System;

namespace Plugins.ApplicationGateway.Models
{
    public class PaymentPlanApplicationData
    {
        public int Term { get; set; } 
        public double InterestRate { get; set; }
        public double InstalmentAmount
        {
            get
            {
                return (double)Principal / Term;
            }
        }
        public double Principal { get; set; }
        public DateTime DisbursemnetDate { get; set; } = DateTime.Now;
        public int InvoiceDay { get; set; }
    }
}
