namespace ServiceGateway.Core.Models
{
    public class MerchantCredentialData : CacheData
    {
        public string MerchantID { get; set; }
        public string MerchantName { get; set; }
        public string PrefixName { get; set; }
        public string ProfileID { get; set; }
        public string ChannelID { get; set; }
        public string ChannelName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SignMethod { get; set; }
        public string KeySign { get; set; }
        public string KeyVerify { get; set; }
    }
}