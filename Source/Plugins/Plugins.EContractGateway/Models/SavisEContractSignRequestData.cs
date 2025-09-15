namespace Plugins.EContractGateway.Models
{
    public class SavisEContractSignRequestData : SavisBaseRequestData
    {
        public string UserConnectId { get; set; }
        public string DocumentCode { get; set; }
        public LocationData Location { get; set; }
        public DeviceData DeviceInfo { get; set; }
        public string SignatureBase64 { get; set; }
    }
}