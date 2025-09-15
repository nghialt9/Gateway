namespace Plugins.EContractGateway.Models
{
    public class DeviceUpdateData
    {
        public string RequestID { get; set; }

        public string CIFNumber { get; set; }
        public DeviceData DeviceInfo { get; set; }
        public LocationData Location { get; set; }
    }
}