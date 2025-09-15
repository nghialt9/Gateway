namespace Plugins.EContractGateway.Models
{
    public class SavisDeviceUpdateRequestData : SavisBaseRequestData
    {
        public string UserConnectId { get; set; }
        public string DeviceId => DeviceInfo.DeviceId;
        public DeviceData DeviceInfo { get; set; }
        public LocationData Location { get; set; }
    }
}