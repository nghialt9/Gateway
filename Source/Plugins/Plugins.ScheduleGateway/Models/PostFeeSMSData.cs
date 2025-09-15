using System;

namespace Plugins.ScheduleGateway.Models
{
    public class PostFeeSMSData
    {
        public string ACCOUNT_NUMBER { get; set; }
        public string PHONE_NUMBER { get; set; }
        public int DAILY_TAD { get; set; }
        public DateTime? INVOICE_DATE { get; set; }
        public DateTime? NEXT_INVOICE_DATE { get; set; }
    }
}