namespace Plugins.ApplicationGateway.Models
{
    public class VideoTicketCreateRequestData
    {
        public string ApplicationNumber { get; set; }
        public string FullName { get; set; }
        public string IdentityCard { get; set; }
        public string PhoneNumber { get; set; }
        public string AgentID { get; set; }
        public string AgentEmail { get; set; }
    }
}