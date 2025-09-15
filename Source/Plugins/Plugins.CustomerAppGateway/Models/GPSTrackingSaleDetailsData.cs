using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingSaleDetailsData
    {

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public long MeetingTime { get; set; }

        [DataMember]
        public string Address { get; set; }

        [DataMember]
        public string Reason { get; set; }

        public string SaleCode { get; set; }
    }

}
