using System.Collections.Generic;

namespace Plugins.AuthenticationGateway.Models
{
    public class GPSTrackingListUsersData
    {
        public string Keyword { get; set; }
        public int PageIndex { get; set; }
        public int PageCount { get; set; }
        public int Total { get; set; }
        public List<GPSTrackingUserData> List { get; set; }
    }
}