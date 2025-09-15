using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceAssignSaleData
    {
        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "distance")]
        public float? distance { get; set; }

        [DataMember(Name = "avgRating")]
        public float? AvgRating { get; set; }

        [DataMember(Name = "latestUpdate")]
        public DateTime LatestUpdate { get; set; }

        [DataMember(Name = "sla")]
        public int? SLA { get; set; }

        [DataMember(Name = "saleLocation")]
        public Dictionary<string,object> SaleLocation { get; set; }

        [DataMember(Name = "sale")]
        public Dictionary<string, object> Sale { get; set; }

        public List<float> GetSaleLocation()
        {
            string location = SaleLocation["coordinates"] as string;
            if(string.IsNullOrEmpty(location) == false)
            {
                return FunctionBase.Deserialize<List<float>>(location);
            }
            return null;
        }

        public string GetSaleName()
        {
            if (Sale.ContainsKey("FullName"))
                return Sale["FullName"] as string;
            return "";
        }

        public string GetSalePhone()
        {
            if (Sale.ContainsKey("Mobile"))
                return Sale["Mobile"] as string;
            return "";
        }

        public string GetSaleAvatar()
        {
            if (Sale.ContainsKey("PhotoUrl"))
                return Sale["PhotoUrl"] as string;
            return "";
        }

    }
}