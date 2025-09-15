namespace Plugins.ApplicationGateway.Models
{
    public class KBankReportData
    {
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string CreditSource { get; set; } = "None";
        public string CreditResult { get; set; }
        public int CreditStatusIn12 { get; set; } = 0;
        public int CreditStatusIn06 { get; set; } = 0;

        public string ContactDate { get; set; }
        public string ApplicationResult { get; set; } = "Y";
        public string Reason { get; set; }
        public long CreditLine { get; set; }
        public float InterestRate { get; set; } = 0;
        public string CardIssueDate { get; set; }
        public int DueDate { get; set; } = 6;
        public string SourcePlatform { get; set; }
    }
}