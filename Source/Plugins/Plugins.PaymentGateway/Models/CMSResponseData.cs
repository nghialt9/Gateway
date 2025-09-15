namespace Plugins.PaymentGateway.Models
{
    public class CMSResponseData
    {
        public string Status { get; set; }
        public string RefNum { get; set; }
        public string AuthId { get; set; }
        public string ErrorCode { get; set; }
    }
}