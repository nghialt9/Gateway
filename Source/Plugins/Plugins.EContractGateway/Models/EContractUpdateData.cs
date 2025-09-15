namespace Plugins.EContractGateway.Models
{
    public class EContractUpdateData
    {
        public string CIFNumber { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }

        public string RequestID { get; set; }
    }
}