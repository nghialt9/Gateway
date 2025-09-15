namespace Plugins.ApplicationGateway.Models.RequestModels
{
    public class VerifyChipWithBCARequest
    {
        public string IDNumber { get; set; }
        public string DOB { get; set; }
        public string DOE { get; set; }
        public string LoanApplicationID { get; set; }
        public string ChipID { get; set; }
    }
}
