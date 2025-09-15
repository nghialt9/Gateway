using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceAppSettingData
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "group")]
        public string Group { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "title")]
        public string Title { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime? CreatedAt { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
