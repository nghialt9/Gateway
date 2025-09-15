namespace ServiceGateway.Core.Models
{
    public class MerchantData : CacheData
    {
        public string MerchantID { get; set; }
        public string MerchantGUID { get; set; }
        public string MerchantName { get; set; }
        public string PrefixName { get; set; }
        public string DisplayName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string BranchCode { get; set; }
        public string CountryCode { get; set; }
        public string StateCode { get; set; }
        public string CityCode { get; set; }
        public string PostalCode { get; set; }
        public string AddressLine01 { get; set; }
        public string AddressLine02 { get; set; }
        public string AddressLine03 { get; set; }
        public string Website { get; set; }
        public string Logo { get; set; }
        public string ResponsePage { get; set; }
        public string PostURL { get; set; }
        public bool IsDisable { get; set; }
    }
}