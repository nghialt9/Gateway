
using System;

namespace Plugins.NotificationGateway.Models
{
    public  class DopUpdateRenewStatusRequest
    {
        public DateTime RequestDateTime { get; set; }
        public string RequestID { get; set; }
        public string PhoneNumber { get; set; }
        public string CIFNumber { get; set; }
        public string Status { get; set; }
    }
}
