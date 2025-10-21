using Plugins.CMSGateway.Enum;

namespace Plugins.CMSGateway.Models.Operation
{
    public class OperationRequest
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public OperationTypeEnum Type { get; set; }
        public string MerchantId { get; set; }
        public string TerminalId { get; set; }
        public string OriginatorRefnum { get; set; }
        public string NetworkRefnum { get; set; }
        public byte OperCount { get; set; }
        public string MerchantName { get; set; }
        public string OperType { get; set; }
        public string Message { get; set; }
    }
}