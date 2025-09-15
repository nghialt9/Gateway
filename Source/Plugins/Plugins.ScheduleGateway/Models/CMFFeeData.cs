using System;

namespace Plugins.ScheduleGateway.Models
{
    public class CMFFeeData
    {
        /// <summary>
        /// STK
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// So dien thoai
        /// </summary>
        public string PhoneNumber { get; set; }
        public double DailyTAD { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? NextInvoiceDate { get; set; }
        public DateTime? ProcessDate { get; set; }
        public int ProductID { get; set; }
        public int CreditLimit { get; set; }
        public string AccountStatus { get; set; }
        public string CardStatus { get; set; }
        public DateTime? CardExpiryDate { get; set; }

    }
}
