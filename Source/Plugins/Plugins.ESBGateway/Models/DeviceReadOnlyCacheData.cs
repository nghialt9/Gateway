using ServiceGateway.Core.Models;

namespace Plugins.ESBGateway.Models
{
    public class DeviceReadOnlyCacheData : CacheData
    {
        public string RequestID { get; set; }
        public string CIFNumber { get; set; }
        public string PhoneNumber { get; set; }

        public string AppCodeName { get; set; }
        public string AppName { get; set; }
        public string AppVersion { get; set; }
        public string AppType { get; set; }
        public string Language { get; set; }

        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
    }
}