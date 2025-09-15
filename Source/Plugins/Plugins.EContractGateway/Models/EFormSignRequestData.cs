namespace Plugins.EContractGateway.Models
{
    public class EFormSignRequestData
    {
        public string RequestID { get; set; }
        public string CIFNumber { get; set; }
        public string EFormCode { get; set; }
        public DeviceData DeviceInfo { get; set; }
        public LocationData Location { get; set; }
        public string LoanType { get; set; }
    }
}