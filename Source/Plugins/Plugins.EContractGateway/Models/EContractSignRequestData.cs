namespace Plugins.EContractGateway.Models
{
    public class EContractSignRequestData
    {
        public string RequestID { get; set; }
        public string CIFNumber { get; set; }
        public string EContractCode { get; set; }
        public DeviceData DeviceInfo { get; set; }
        public LocationData Location { get; set; }
        public string SignatureURL { get; set; }
        public string LoanType { get; set; }
    }
}