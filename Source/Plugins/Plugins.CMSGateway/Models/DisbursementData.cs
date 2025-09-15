namespace Plugins.CMSGateway.Models
{
    public class DisbursementData
    {
        public string DisbursementType { get; set; }
        public string AccountNumber { get; set; }
        public long CreateDate { get; set; }
        public string Trace { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string OriginalTrace { get; set; }
        public string ReferenceNumber { get; set; }
        public string OriginalCreateDate { get; set; }
    }

    public class CMSResponseData
    {
        public string Status { get; set; }
        public string RefNum { get; set; }
        public string AuthId { get; set; }
        public string ErrorCode { get; set; }
    }
}
