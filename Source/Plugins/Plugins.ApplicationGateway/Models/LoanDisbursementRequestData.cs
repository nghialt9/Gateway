namespace Plugins.ApplicationGateway.Models
{
    public class LoanDisbursementRequestData
    {
        public string CIFNumber { get; set; }
        public string AccountNo { get; set; }
        public string CardNo { get; set; }
        public double Amount { get; set; }
        public string CustomerName { get; set; }
        public int Term { get; set; }
        public string BankCode { get; set; } // not verify
        public string Description { get; set; }
        public string Ref { get; set; }
        public string Partner { get; set; }
    }
}
