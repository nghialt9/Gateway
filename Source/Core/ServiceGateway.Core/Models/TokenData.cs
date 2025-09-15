using ServiceGateway.Core.Enum;

namespace ServiceGateway.Core.Models
{
    public class TokenData : CacheData
    {
        public string TokenCode { get; set; }
        public string UserName { get; set; }
        public string OwnerID { get; set; }
        public AppTypeEnum AppType { get; set; }
        public string DateTimeCreate { get; set; }
    }
}