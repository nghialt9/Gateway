namespace Plugins.CustomerAppGateway.Models
{
    public class DisbursementTicketData
    {
        public long TicketID { get; set; }
        public string CIFNumber { get; set; }
        public string RequestStatus { get; set; }
        public string CRMStatus { get; set; }
        public string Note { get; set; }
        public string TicketGUID { get; set; }
        public string TicketType { get; set; }
    }
}
