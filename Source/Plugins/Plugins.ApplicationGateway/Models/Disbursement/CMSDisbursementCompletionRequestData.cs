namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class CMSDisbursementCompletionRequestData
    {
        public string SourceAccount { get; set; }
        public string Datetime { get; set; }
        public string OriginalDatetime { get; set; }
        public string Trace { get; set; }
        public string OriginalTrace { get; set; }
        public string RefNum { get; set; }
        public double Amount { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string Currency { get; set; }
    }
}
