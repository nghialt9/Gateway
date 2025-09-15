namespace Plugins.CustomerAppGateway.Models
{
    public class DeviceData
    {
        public string DeviceID { get; set; }
        public string DeviceOSVersion { get; set; }
        public string DeviceModel { get; set; }
        public string SecurityType { get; set; }
        public bool IsMockLocation { get; set; }
        public bool IsJailBroken { get; set; }
    }
}