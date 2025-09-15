namespace Plugins.CRMGateway.Models
{
    class CRMDisbursementRequestData
    {
        public string Id { get; set; }
        public string CIF { get; set; }
        public string ApplicationNumber { get; set; }
        public string FullName { get; set; }
        public string Identity { get; set; }
        public string AccountNumber { get; set; }
        public string AccountId { get; set; }
        public decimal DisbursedAmountRequest { get; set; }
        public string PeriodNumber { get; set; }
        public string Bank { get; set; }
        public string BankAccount { get; set; }
        public string AccountHolder { get; set; }
        public string BranchName { get; set; }
        public string DisbursementPurpose { get; set; }
        public string Documents { get; set; }
        public bool IsAutoApprove { get; set; }
        public string Status { get; set; }
    }
}
