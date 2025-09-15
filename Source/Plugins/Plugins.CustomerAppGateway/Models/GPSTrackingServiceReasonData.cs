using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceReasonData
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "parentId")]
        public string ParentId { get; set; }

        [DataMember(Name = "type")]
        public int? Type { get; set; }

        [DataMember(Name = "content")]
        public string Content { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime? CreatedAt { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
