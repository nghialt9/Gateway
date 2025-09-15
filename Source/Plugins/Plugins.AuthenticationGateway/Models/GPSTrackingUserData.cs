using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.AuthenticationGateway.Models
{
    public class GPSTrackingUserData
    {
        public int EmployeeId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public bool Sex { get; set; }
        public DateTime? Birthday { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string WorkLocationProvince { get; set; }
        public string PhotoUrl { get; set; }

        [NotMapped]
        public string ImageBase64 { get; set; } = "";
    }
}