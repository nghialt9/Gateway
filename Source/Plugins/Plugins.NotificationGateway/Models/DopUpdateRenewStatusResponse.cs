using System;
using System.Collections.Generic;

namespace Plugins.NotificationGateway.Models
{
    public class DopUpdateRenewStatusResponse
    {
        public List<object> Data { get; set; }
        public string ResponseId { get; set; }
        public DateTime ResponseDateTime { get; set; }
        public bool ResponseSuccess { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
    }
}