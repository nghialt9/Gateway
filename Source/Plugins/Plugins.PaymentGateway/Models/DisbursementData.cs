namespace Plugins.PaymentGateway.Models
{
    public class DisbursementData
    {
        public string DisbursementType { get; set; }
        public string ParnerCode { get; set; }
        public string TerminalCode { get; set; }
        public string TransactionReference { get; set; }
        public string IPAddress { get; set; }
        public string BankCode { get; set; }
        public string BankTransactionNo { get; set; }
        public string AccountNumber { get; set; }
        public string Trace { get; set; }
        public decimal Amount { get; set; }
        public long CreateDate { get; set; }

        public string OriginalTrace { get; set; }
        public string OriginalCreateDate { get; set; }
        public string ReferenceNumber { get; set; }
    }
}