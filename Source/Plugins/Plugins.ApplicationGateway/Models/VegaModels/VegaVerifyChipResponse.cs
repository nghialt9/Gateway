using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models.VegaModels
{
    [DataContract]
    public class VegaVerifyChipResponse
    {
        [DataMember(Name = "status_code")]
        public int StatusCode { get; set; }

        [DataMember(Name = "c06_status_code")]
        public int C06StatusCode { get; set; }

        [DataMember(Name = "detail")]
        public string Detail { get; set; }

        [DataMember(Name = "data")]
        public Data Data { get; set; }

        [DataMember(Name = "xgw_transaction_id")]
        public string XgwTransactionId { get; set; }

    }

    [DataContract]
    public class Data
    {
        [DataMember(Name = "signature_check_detail")]
        public object SignatureCheckDetail { get; set; }

        [DataMember(Name = "api_check_detail")]
        public ApiCheckDetail ApiCheckDetail { get; set; }
    }

    [DataContract]
    public class ApiCheckDetail
    {
        [DataMember(Name = "accuracy")]
        public int Accuracy { get; set; }

        [DataMember(Name = "detail")]
        public string Detail { get; set; }

        [DataMember(Name = "data")]
        public object data { get; set; }
    }
}
