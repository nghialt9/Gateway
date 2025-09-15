namespace Plugins.ESBGateway.Models
{
    public class EContractData
    {
        public string EContractName { get; set; }
        public string EContractCode { get; set; }

        public string EContractFilePreview { get; set; }
        public string EContractImagePreview { get; set; }

        public int? Step { get; set; }
        public int? NextStep { get; set; }
        public string StepDescription { get; set; }
        public string LoanType { get; set; }
        public int DisbursementID { get; set; }
    }
}