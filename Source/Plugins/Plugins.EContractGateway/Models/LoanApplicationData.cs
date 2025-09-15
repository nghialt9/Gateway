namespace Plugins.EContractGateway.Models
{
    public class LoanApplicationData
    {
        public int? LoanDuration { get; set; }
        public int? Source { get; set; }
        public int PreviousSource { get; set; }
        public string OldIdentityNumber { get; set; }
    }
}
