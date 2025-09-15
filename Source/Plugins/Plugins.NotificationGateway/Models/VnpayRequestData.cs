namespace Plugins.NotificationGateway.Models
{
    public class VnpayRequestData
    {
        public string PhoneNumber { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public string ProductType { get; set; }
        public string ShortMessage { get; set; }
        public string RequestId { get; set; }
        public string Payload { get; set; }
    }
}
