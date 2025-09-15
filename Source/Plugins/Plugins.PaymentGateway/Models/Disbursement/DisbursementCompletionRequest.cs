using System;

namespace Plugins.PaymentGateway.Models.Disbursement
{
    public class DisbursementCompletionRequest
    {
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string RefNum { get; set; }
        public string Trace { get; set; }
        public string OriginalTrace { get; set; }
        public DateTime DateTime { get; set; }
        public DateTime OriginalDateTime { get; set; }
    }
}