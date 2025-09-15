namespace Plugins.CRMGateway.Models
{
    public class TicketDisbursementRequestData : TicketRequestData
    {
        public string TicketGUID { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public long AccountID { get; set; }
        public decimal RequestAmount { get; set; }
        public int TenorNumber { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankAccountName { get; set; }
        public string Description { get; set; }
        public bool IsAuto { get; set; }
    }
}
