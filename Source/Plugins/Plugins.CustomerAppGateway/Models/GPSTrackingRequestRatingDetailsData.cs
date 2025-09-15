using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    public class GPSTrackingRequestRatingDetailsData
    {
        [DataMember(Name = "rating")]
        public int Rating { get; set; }

        [DataMember(Name = "ratingReason")]
        public string RatingReason { get; set; }
    }
}
