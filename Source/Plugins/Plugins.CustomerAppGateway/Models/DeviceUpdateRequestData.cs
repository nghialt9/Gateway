namespace Plugins.CustomerAppGateway.Models
{
    public class DeviceUpdateRequestData
    {
        public string CIFNumber { get; set; }
        public string OTPNumber { get; set; }
        public string TokenCode { get; set; }
        public string AccountNumber { get; set; }
        public DeviceSignData DeviceInfo { get; set; }
        public DeviceLocationData Location { get; set; }
    }

    public class DeviceSignData
    {
        public string AppCodeName { get; set; }
        public string AppName { get; set; }
        public string AppVersion { get; set; }
        public string AppType { get; set; }
        public string Language { get; set; }
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
    }

    public class DeviceLocationData
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string GeoLocation { get; set; }
    }
}