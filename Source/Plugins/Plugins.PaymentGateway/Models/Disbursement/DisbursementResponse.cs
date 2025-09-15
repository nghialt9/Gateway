using System;

namespace Plugins.PaymentGateway.Models.Disbursement
{
    public class DisbursementResponse
    {
        public int Status { get; set; }
        public string RefNum { get; set; }
        public string AuthId { get; set; }
    }
}