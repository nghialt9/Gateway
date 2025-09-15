using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingCancelRequestData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        [DataMember]
        public string Id { get; set; }

        [DataMember]
        public string ReasonId { get; set; }
    }
}
