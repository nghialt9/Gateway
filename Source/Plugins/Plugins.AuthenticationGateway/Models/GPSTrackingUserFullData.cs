using System;

namespace Plugins.AuthenticationGateway.Models
{
    public class GPSTrackingUserFullData : GPSTrackingUserData
    {
        public string CodeNumber { get; set; }
        public DateTime? OfficialDate { get; set; }
        public string EmployeeStatusName { get; set; }
        public DateTime? DateOffWork { get; set; }
        public string DepartmentName0 { get; set; }
        public string JobPositionName { get; set; }
        public string TitleName { get; set; }
        public string Manager0 { get; set; }
    }
}