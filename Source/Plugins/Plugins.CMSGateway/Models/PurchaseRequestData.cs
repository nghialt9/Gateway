using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    public class PurchaseRequestData
    {
        public string CardID { get; set; }
        public decimal Amount { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string Trace { get; set; }
        public string RefNum { get; set; } // purchase reversal
        public string DateExpire { get; set; }
        public string PaymentDate { get; set; }
        public DateTime PaymentDateTime => FunctionBase.ToDateTime(PaymentDate, PatternEnum.DateTime);
    }
}