namespace Plugins.CustomerAppGateway.Models
{
    public class InsuranceResponseData
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public OpesContent Content { get; set; }
    }

    public class OpesContent
    {
        public string ProposalUrl { get; set; }
    }
}
