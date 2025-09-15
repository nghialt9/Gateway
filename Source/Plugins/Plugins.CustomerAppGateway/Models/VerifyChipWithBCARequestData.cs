namespace Plugins.CustomerAppGateway.Models
{
    public class VerifyChipWithBCARequestData
    {
        public string IDNumber { get; set; }
        public string DOB { get; set; }
        public string DOE { get; set; }
        public string ChipID { get; set; }
    }
}