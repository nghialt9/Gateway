using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingSaveRequestData : GPSTrackingIncludeResponseData
    {
        public string RequestID { get; set; }

        [DataMember]
        public string SaleCode { get; set; }

        [DataMember]
        public string Id { get; set; }

        [DataMember]
        public string DeviceToken { get; set; }

        [DataMember]
        public string CustomerFullname { get; set; }

        [DataMember]
        public string CustomerPID { get; set; }

        [DataMember]
        public string CustomerPhoneNumber { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public int MoneyRequest { get; set; }

        [DataMember]
        public string Address { get; set; }

        [DataMember]
        public List<float> Coordinates { get; set; }

        [DataMember]
        public string Note { get; set; }

        [DataMember]
        public string ReferralCode { get; set; }

        [DataMember]
        public bool? IsRetry { get; set; }

        public bool IsCreateNew()
        {
            return FunctionBase.IsAllNullOrWhiteSpace(Id);
        }
    }
}
