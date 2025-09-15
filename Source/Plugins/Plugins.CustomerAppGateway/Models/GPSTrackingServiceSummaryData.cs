using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceSummaryData
    {
        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "initial")]
        public int Initial { get; set; }

        [DataMember(Name = "inProgress")]
        public int InProgress { get; set; }

        [DataMember(Name = "completed")]
        public int Completed { get; set; }

        [DataMember(Name = "failed")]
        public int Failed { get; set; }

        [DataMember(Name = "cancelled")]
        public int Cancelled { get; set; }
    }
}