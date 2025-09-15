using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingSaleData
    {

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public long MeetingTime { get; set; }

        [DataMember]
        public string Address { get; set; }

        [DataMember]
        public string Reason { get; set; }

        [DataMember]
        public string SaleCode { get; set; }

        [DataMember]
        public int? SLA { get; set; } = 0;

        [DataMember]
        public string Avatar { get; set; }

        [DataMember]
        public float? AvgRating { get; set; } = 0;
        
        [DataMember]
        public string SLAInText
        {
            get
            {
                int slaValue = SLA ?? 0;
                string text = "";
                int hours = Convert.ToInt32(Math.Floor((slaValue / 60f)));
                int minutes = slaValue - (hours * 60);
                if (hours > 0)
                {
                    text = $"{hours} giờ";
                    if (minutes > 0)
                    {
                        text += $" {minutes} phút";
                    }
                }
                else
                {
                    text = $"{minutes} phút";
                }

                return text;
            }
        }
    }

}
