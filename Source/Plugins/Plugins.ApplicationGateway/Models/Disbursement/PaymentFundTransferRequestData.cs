using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class PaymentFundTransferRequestData
    {
        public string AccountNo { get; set; }
        public string CardNo { get; set; }
        public string BankCode { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }
    }
}
