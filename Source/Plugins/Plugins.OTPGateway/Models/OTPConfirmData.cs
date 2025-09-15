namespace Plugins.OTPGateway.Models
{
    public class OTPConfirmData
    {
        public string RawRequestID { get; set; }
        public string HashOTPNumber { get; set; }

        public string RequestID { get; set; }
        public string CIFNo { get; set; }
        public string SourceAccount { get; set; }
        public string ActionCode { get; set; }
        public decimal TransactionAmount { get; set; } = 0;
        public string CurrencyCode { get; set; } = "704";
        public string TokenCode { get; set; }
        public string AuthenticationTypeCode { get; set; }
    }
}