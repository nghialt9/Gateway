using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class TicketRequestData
    {
        public string CIFNumber { get; set; }
        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();
		public string DeviceID { get; set; }
		public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; } = "PASSIVE";
		public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool IsMockLocation { get; set; }
        public bool IsJailBroken { get; set; }
        public string CurrentAddress { get; set; }
    }
}