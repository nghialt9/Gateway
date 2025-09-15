using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class CreateTicketFromVappRequestData
    {
        public string CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string Subject { get; set; }
        public string FieldDetail { get; set; }
        public string Note { get; set; }
        public string TicketType { get; set; }
        public string CardStatusChange { get; set; }
        public string Description { get; set; }
        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; } = "PASSIVE";
        public string PlasticType { get; set; }
        public string DeviceID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CurrentAddress { get; set; }
        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();
    }
}