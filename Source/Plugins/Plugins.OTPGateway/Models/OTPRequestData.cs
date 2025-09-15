namespace Plugins.OTPGateway.Models
{
    public class OTPRequestData
    {
        public string RequestID { get; set; }
        public string CIFNo { get; set; }
        public string SourceAccount { get; set; }
        public string PhoneNumber { get; set; }
        public string ActionCode { get; set; }
        public decimal TransactionAmount { get; set; } = 0;
        public string CurrencyCode { get; set; } = "704";
    }
}