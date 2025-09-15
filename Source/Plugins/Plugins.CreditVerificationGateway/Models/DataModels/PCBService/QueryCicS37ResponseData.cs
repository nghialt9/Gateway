namespace Plugins.CreditVerificationGateway.Models.DataModels.PCBService
{
    public class QueryCicS37VegaResponseData : CICData
    {
        public string Status { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
        public string WorstStatus { get; set; }
        //public string S37Cb { get; set; }
        //public string S37Content { get; set; }
        public string ResultS37Id { get; set; }
        public string ResultCustomerId { get; set; }
    }
}
