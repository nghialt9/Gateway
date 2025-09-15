using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingSummaryData
    {
        [DataMember]
        public int InProgress { get; set; }

        [DataMember]
        public int Success { get; set; }

        [DataMember]
        public int Failed { get; set; }

        [DataMember]
        public int Cancelled { get; set; }
    }
}
