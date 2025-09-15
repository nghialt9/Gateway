namespace Plugins.ApplicationGateway.Models
{
    public class VideoTicketCompleteRequestData
    {
        public string TicketID { get; set; }
        public string TicketUniqueID => TicketID;

        public bool Feedback { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }
}