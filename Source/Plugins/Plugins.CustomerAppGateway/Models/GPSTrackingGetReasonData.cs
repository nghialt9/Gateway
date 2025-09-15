using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{

    #region request
    [DataContract]
    public class GPSTrackingGetReasonData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        [DataMember]
        public List<int> Types { get; set; }
    }
    #endregion
}
