namespace ServiceGateway.Model.Models
{
    public class MonitorMessageData
    {
        public string ApplicationID { get; set; }
        public string RequestID { get; set; }
        public string MessageTypeCode { get; set; }
        public string MessageLabel { get; set; }
        public string MessageBody { get; set; }
        public string IsTransaction { get; set; }
        public string DateTimeMonitor { get; set; }
    }
}