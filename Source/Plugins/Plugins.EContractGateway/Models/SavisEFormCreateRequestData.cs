namespace Plugins.EContractGateway.Models
{
    public class SavisEFormCreateRequestData : SavisBaseRequestData
    {
        public string UserConnectId { get; set; }
        public string TimeValidCert { get; set; } = "24h";
        public string Uses { get; set; } = "Yêu cầu cấp ";
        public LocationData Location { get; set; }
        public DeviceData DeviceInfo { get; set; }
    }
}