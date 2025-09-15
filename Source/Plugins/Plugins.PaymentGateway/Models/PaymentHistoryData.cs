using ServiceGateway.Library.Global;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.PaymentGateway.Models
{
    public class PaymentHistoryData
    {
        public string ACCOUNT_NUMBER { get; set; }

        public string INVOICE_MONTH { get; set; }

        public int STATUS_PAID { get; set; }

        public string STATUS_PAID_DESC { get; set; }

        public int INVOICE_MONTHKEY { get; set; }
    }
}
