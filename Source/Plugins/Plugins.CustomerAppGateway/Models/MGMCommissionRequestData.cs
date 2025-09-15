namespace Plugins.CustomerAppGateway.Models
{
    public class MGMCommissionRequestData
    {
        public MGMBankData Bank { get; set; }
        public MGMPostData Post { get; set; }

        public string PhoneNumber { get; set; }
        public string CommissionType { get; set; }
    }
}