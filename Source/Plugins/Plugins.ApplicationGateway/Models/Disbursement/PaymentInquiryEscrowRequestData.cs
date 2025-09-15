namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class PaymentInquiryEscrowRequestData
    {
        public string AccountNo { get; set; }
        public string CardNo { get; set; }
        public string BankCode { get; set; }
        public string Description { get; set; }
    }
}
