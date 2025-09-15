using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceWrapAppSettingData
    {
        [DataMember(Name = "appSetting")]
        public List<GPSTrackingServiceAppSettingData> AppSettings { get; set; }
    }
}
