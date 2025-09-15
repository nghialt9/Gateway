using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{

    [DataContract]
    public class GPSTrackingDeviceData
    {
        [DataMember]
        public string DeviceId { get; set; }
    }
}
