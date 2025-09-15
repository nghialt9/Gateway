using System;
using ServiceGateway.Core.Models;

namespace Plugins.PaymentGateway.Models
{
    public class CMSPaymentData : CacheData
    {
        public string MerchantName { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string PilotAccount { get; set; }
        public byte HourStart { get; set; }
        public byte HourEnd { get; set; }
        public bool IsDisable { get; set; }
    }
}