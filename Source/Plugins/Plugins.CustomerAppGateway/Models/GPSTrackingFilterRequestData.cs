
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingFilterRequestData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        [DataMember]
        public int PageIndex { get; set; }

        [DataMember]
        public int PageCount { get; set; }

        [DataMember]
        public List<int> ListStatus { get; set; }
    }
}
