namespace Plugins.CustomerAppGateway.Models
{
    public class OmniCustomerResponseData
    {
        public string RequestId { get; set; }
        public string ClientIp { get; set; }
        public string ServerIp { get; set; }
        public string Code { get; set; }
        public string Desc { get; set; }
    }
    public class OmniCustomerResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string RequestId { get; set; }
        public string Desc { get; set; }
        public OmniCustomerResponseData Data { get; set; }
    }
}
