using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingGetRequestDetailsData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        /// <summary>
        /// GPSTracking RequestId
        /// </summary>
        [DataMember]
        public string Id { get; set; }
    }
}
