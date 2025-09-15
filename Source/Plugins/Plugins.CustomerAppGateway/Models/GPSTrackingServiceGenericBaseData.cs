using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{

    [DataContract]
    public class GPSTrackingServiceGenericBaseData<T> : GPSTrackingServiceBaseData
    {
        [DataMember(Name = "data")]
        public T Data { get; set; }

        [DataMember(Name = "pagination")]
        public GPSTrackingServicePaginationData Pagination { get; set; }

        [DataMember(Name = "summary")]
        public GPSTrackingServiceSummaryData Summary { get; set; }

        [DataMember(Name = "sales")]
        public List<GPSTrackingServiceAssignSaleData> Sales { get; set; }

    }
}
