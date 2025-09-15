using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingAssignSaleData
    {
        [DataMember]
        public string SaleCode { get; set; }

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public float? AvgRating { get; set; }

        [DataMember]
        public List<float> Location { get; set; }

        /// <summary>
        /// in munites
        /// </summary>
        [DataMember]
        public int SLA { get; set; }

        [DataMember]
        public string Avatar { get; set; }

        [DataMember]
        public string SLAInText
        {
            get
            {
                string text = "";
                int hours = Convert.ToInt32(Math.Floor((SLA / 60f)));
                int minutes = SLA - (hours * 60);
                if(hours > 0)
                {
                    text = $"{hours} giờ";
                    if(minutes > 0)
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
