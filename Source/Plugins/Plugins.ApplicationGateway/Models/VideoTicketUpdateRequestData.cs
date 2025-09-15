namespace Plugins.ApplicationGateway.Models
{
    public class VideoTicketUpdateRequestData
    {
        public string TicketID { get; set; }
        public string TicketUniqueID => TicketID;

        public bool IsInCall { get; set; }
        public bool IsReconnectCall { get; set; }
        public string Status { get; set; }
        public string TicketStatus => Status;

        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string Address { get; set; }


        public bool Feedback { get; set; }
        public bool IsGoodFeedBack => Feedback;
    }
}