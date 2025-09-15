namespace Plugins.ApplicationGateway.Models
{
    public class EContractCustomerData
    {
        public string CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string IdentityNumber { get; set; }
        public string CardMark { get; set; }
        public string CardType { get; set; }
        public string SaleConsultant { get; set; }
        public bool IsSignEForm { get; set; }
        public bool IsSignEContract { get; set; }
        public bool IsSignEContractDisbursement { get; set; }
        public bool IsSignEFormDisbursement { get; set; }
        public string Email { get; set; }
    }
}
