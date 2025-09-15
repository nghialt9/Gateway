using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    public class GPSTrackingServiceDeviceDetailsData
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "deviceToken")]
        public string DeviceToken { get; set; }

        [DataMember(Name = "deviceName")]
        public string DeviceName { get; set; }

        [DataMember(Name = "platform")]
        public string Platform { get; set; }

        [DataMember(Name = "status")]
        public bool Status { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime? CreatedAt { get; set; }

        [DataMember(Name = "version")]
        public string Version { get; set; }

        [DataMember(Name = "pnsEnabled")]
        public bool PnsEnabled { get; set; }

        [DataMember(Name = "model")]
        public string Model { get; set; }

        [DataMember(Name = "systemName")]
        public string SystemName { get; set; }

        [DataMember(Name = "systemVersion")]
        public string SystemVersion { get; set; }

        [DataMember(Name = "tablet")]
        public bool Tablet { get; set; }
    }
}
