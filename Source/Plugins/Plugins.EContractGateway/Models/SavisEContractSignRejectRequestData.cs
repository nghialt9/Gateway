namespace Plugins.EContractGateway.Models
{
    public class SavisEContractSignRejectRequestData : SavisBaseRequestData
    {
        public string UserConnectId { get; set; }
        public string DocumentCode { get; set; }
        public string Reason { get; set; }
        public LocationData Location { get; set; }
        public DeviceData DeviceInfo { get; set; }
    }
}