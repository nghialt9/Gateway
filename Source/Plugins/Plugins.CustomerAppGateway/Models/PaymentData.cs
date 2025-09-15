namespace Plugins.CustomerAppGateway.Models
{
    public class PaymentData
    {
        public string AccountNumber { get; set; }
        public int Amount { get; set; }
        public string FullName { get; set; }
        public string PaymentType { get; set; }
    }
}