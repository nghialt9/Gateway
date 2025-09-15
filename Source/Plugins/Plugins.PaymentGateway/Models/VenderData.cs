namespace Plugins.PaymentGateway.Models
{
    public class VenderData
    {
        public string RequestDate { get; set; }
        public string ResponseCode { get; set; }
        public string RequestMessage { get; set; }
        public decimal Fee { get; set; }
    }
}