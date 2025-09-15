namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class CMSDisbursementTransferRequestData
    {
        public string SourceAccount { get; set; }
        public string Datetime { get; set; }
        public string Trace { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
    }
}
