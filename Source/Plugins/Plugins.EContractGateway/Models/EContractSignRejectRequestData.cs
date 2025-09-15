namespace Plugins.EContractGateway.Models
{
    public class EContractSignRejectRequestData
    {
        public string RequestID { get; set; }
        public string CIFNumber { get; set; }
        public string EContractCode { get; set; }
        public string Reason { get; set; }
        public string LoanType { get; set; }
        public DeviceData DeviceInfo { get; set; }
        public LocationData Location { get; set; }
    }
}