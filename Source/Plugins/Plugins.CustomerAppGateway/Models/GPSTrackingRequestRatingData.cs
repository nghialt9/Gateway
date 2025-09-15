using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingRequestRatingData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        [DataMember]
        public string Id { get; set; }

        [DataMember]
        public int Rating { get; set; }

        [DataMember]
        public string RatingReason { get; set; }
    }
}
