namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationPayLoadData
    {
        public string Consent { get; set; }
        public string JWT { get; set; }
        public string OTP { get; set; }
        public int RemainingSeconds { get; set; }
        public string RequestId { get; set; }
        public string SADRequestId { get; set; }
        public string DocumentCode { get; set; }
        public string ContractUrl { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; }
    }
}