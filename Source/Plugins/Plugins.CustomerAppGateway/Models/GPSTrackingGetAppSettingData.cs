using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{

    #region request
    [DataContract]
    public class GPSTrackingGetAppSettingData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }
    }
    #endregion
}
