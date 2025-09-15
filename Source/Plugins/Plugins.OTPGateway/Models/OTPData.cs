using ServiceGateway.Core.Models;

namespace Plugins.OTPGateway.Models
{
    public class OTPData : CacheData
    {
        public string RequestID { get; set; }
        public string CIFNo { get; set; }
        public string SourceAccount { get; set; }
        public string PhoneNumber { get; set; }
        public string ActionCode { get; set; }
        public decimal TransactionAmount { get; set; }
        public string CurrencyCode { get; set; }
        public string TokenCode { get; set; }
        public string AuthenticationTypeCode { get; set; }
        public string OTPNumber { get; set; }
        public int RetryCount { get; set; }
    }
}