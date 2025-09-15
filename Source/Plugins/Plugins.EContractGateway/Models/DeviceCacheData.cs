using ServiceGateway.Core.Models;

namespace Plugins.EContractGateway.Models
{
    public class DeviceCacheData : CacheData
    {
        public string RequestID { get; set; }
        public string PhoneNumber { get; set; }
        public string CIFNumber { get; set; }
        public string AppCodeName { get; set; }
        public string AppName { get; set; }
        public string AppVersion { get; set; }
        public string AppType { get; set; }
        public string Language { get; set; }
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string JWT { get; set; }
        public string SadRequestId { get; set; }

        /// <summary>
        ///     RequestId from Savis call ESB, avoid duplicate field name with our RequestID
        /// </summary>
        public string PartnerRequestId { get; set; }
    }
}