namespace Plugins.ApplicationGateway.Models
{
    public class ReloadMasterDataResponse
    {
        public string RequestId { get; set; }
        public string ClientIp { get; set; }
        public string ServerIp { get; set; }
        public string Code { get; set; }
        public string Desc { get; set; }
    }
    public class ReloadMasterData
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string RequestId { get; set; }
        public string Desc { get; set; }
        public ReloadMasterDataResponse Data { get; set; }
    }
}
