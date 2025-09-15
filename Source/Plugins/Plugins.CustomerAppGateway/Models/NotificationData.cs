using System;
using System.Runtime.Serialization;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationData
    {
        public int NotificationID { get; set; }
        public string NotificationTitle { get; set; }
        public string NotificationType { get; set; }
        public string PhotoUrl { get; set; }
        public string ShortDescription { get; set; }
        public string FullContent { get; set; }
        public bool IsRead { get; set; }
        public bool IsFeature { get; set; }

        [IgnoreDataMember]
        public DateTime DateCreate { get; set; }

        public string DateTimeCreate => DateCreate.ToString(PatternEnum.DateTime);
    }
}