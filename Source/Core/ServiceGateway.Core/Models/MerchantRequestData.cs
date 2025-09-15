namespace ServiceGateway.Core.Models
{
    public class MerchantRequestData : CacheData
    {
        public string RequestID { get; set; }
        public string TransactionDate { get; set; }
        public string MerchantID { get; set; }
    }
}