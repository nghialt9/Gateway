namespace Plugins.CMSGateway.Models
{
    public class TicketData
    {
        public long TicketID { get; set; }
        public string RequestStatus { get; set; }
        public string Note { get; set; }
        public bool IsContractOnline { get; set; }
        public string CIFNumber { get; set; }
        public string CRMStatus { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public long DateTimeSync { get; set; }
        public bool IsHasEContract { get; set; }
        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; }
        public string TicketGUID { get; set; }
        public double Rating { get; set; } = 0;
        public string Subject { get; set; }
        public string FieldDetail { get; set; }
        public string ApplicationNumber { get; set; }
        public string TicketType { get; set; }
        public string CardStatusChange { get; set; }
    }
}