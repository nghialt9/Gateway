using System;
using System.Collections.Generic;

using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationInsertData
    {
        public int NotificationID { get; set; }
        public string NotificationType { get; set; }
        public string NotificationImage { get; set; }
        public string NotificationTitle { get; set; }
        public string FullContent { get; set; }
        public string ShortDescription { get; set; }
        public int UserIDCreate { get; set; }
        public DateTime DateTimeCreate { get; set; }

        public HashSet<string> Receivers { get; set; } = new HashSet<string>();
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}