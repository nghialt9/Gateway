using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingAppSettingDetailsData
    {
        [DataMember]
        public string Group { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public string Title { get; set; }

        [DataMember]
        public int Value { get; set; }
    }
}
