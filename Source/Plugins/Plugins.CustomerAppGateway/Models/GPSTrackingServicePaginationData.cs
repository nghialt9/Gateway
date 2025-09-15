using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServicePaginationData
    {

        [DataMember(Name = "current_page")]
        public int CurrentPage { get; set; }

        [DataMember(Name = "last_page")]
        public int LastPage { get; set; }

        [DataMember(Name = "per_page")]
        public int PerPage { get; set; }

        [DataMember(Name = "total_pages")]
        public int TotalPages { get; set; }

        [DataMember(Name = "total_rows")]
        public int TotalRows { get; set; }
    }
}
