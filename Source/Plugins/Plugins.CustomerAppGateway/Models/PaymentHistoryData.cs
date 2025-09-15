using Newtonsoft.Json;

namespace Plugins.CustomerAppGateway.Models
{
    public class PaymentHistoryData
    {
        [JsonProperty("INVOICE_MONTH")]
        public string Month { get; set; }

        [JsonProperty("STATUS_PAID_DESC")]
        public string Status { get; set; }
    }
}