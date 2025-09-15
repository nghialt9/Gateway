using System.Collections.Generic;

namespace Plugins.CRMGateway.Models
{
    public class TicketRequestData
    {
        public string AccountNumber { get; set; }
        public string PhoneNumber { get; set; }
        public List<TicketDocumentData> Documents { get; set; } = new List<TicketDocumentData>();
        public string ApplicationNumber { get; set; }
        public string ImageSelfie { get; set; }
        public string CIFNumber { get; set; }
        public bool IsHasEContract { get; set; }
        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; }
		
		public string DeviceID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool IsMockLocation { get; set; }
        public bool IsJailBroken { get; set; }
        public bool IsSkipToCRM { get; set; }
        public string TicketType { get; set; }
        public bool IsRejectedSameDeviceID { get; set; }
        public string CurrentAddress { get; set; }
        public string MemNumber { get; set; }
    }
}