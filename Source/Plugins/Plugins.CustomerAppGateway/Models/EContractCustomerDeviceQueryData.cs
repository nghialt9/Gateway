namespace Plugins.CustomerAppGateway.Models
{
    public class EContractCustomerDeviceQueryData
    {
        public string CIFNumber { get; set; }
        public string AppCodeName { get; set; }
        public string AppName { get; set; }
        public string AppVersion { get; set; }
        public string AppType { get; set; }
        public string Language { get; set; }
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string GeoLocation { get; set; }
    }
}
