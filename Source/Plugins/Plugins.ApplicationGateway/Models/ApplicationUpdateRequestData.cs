namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationUpdateRequestData
    {
        public string RequestID { get; set; }
        public string ApplicationNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string AutoApproveForm { get; set; }
        public int SchemeCode { get; set; }
        public int ApprovedLimit { get; set; }
        public string F1UpdateType { get; set; }
        public string ReasonName { get; set; }
        public string OtherReason { get; set; }
        public string UserId { get; set; }
        public string LogApproval { get; set; }
        public bool IsDigitalCard { get; set; }
    }
}