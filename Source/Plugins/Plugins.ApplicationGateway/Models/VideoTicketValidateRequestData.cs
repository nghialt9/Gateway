namespace Plugins.ApplicationGateway.Models
{
    public class VideoTicketValidateRequestData
    {
        public string TicketID { get; set; }
        public string TicketUniqueID => TicketID;

        public string Code { get; set; }
        public string IDCard { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsCheckTicketUrl { get; set; } = false;
        //validate for mobile app
        public bool IsMobileCustomer { get; set; } = false;

        public VideoTicketData Ticket { get; set; }
    }
}