using Plugins.PaymentGateway.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.PaymentGateway.Models
{
    public class PaymentMGLData
    {
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string TerminalCode { get; set; }
        public string OriginatorRefnum { get; set; }
    }
}
