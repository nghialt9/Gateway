using Plugins.PaymentGateway.Enum;

namespace Plugins.PaymentGateway.Models.Disbursement
{
    public class OperationRequest
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public OperationTypeEnum Type { get; set; }
        public string MerchantId { get; set; }
        public string TerminalId { get; set; }
        public string OriginatorRefnum { get; set; }
        public string MerchantName { get; set; }
        public string OperType { get; set; }
    }
}