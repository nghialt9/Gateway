using System;
using System.Collections.Generic;

namespace Plugins.CRMGateway.Models
{
    public class CreateTicketFromPortalData
    {
        public bool IsSkipToCRM { get; set; }
        public string CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string Subject { get; set; }
        public string FieldDetail { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime? DOB { get; set; }
        public string Sex { get; set; }
        public string PermanentAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string OfficeAddress { get; set; }
        public string IDCard { get; set; }
        public DateTime? IDCardCreatedDate { get; set; }
        public string IDCardPlace { get; set; }
        public string TicketType { get; set; }
        public List<TicketDocumentData> Documents { get; set; } = new List<TicketDocumentData>();
        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; } = "PASSIVE";
        public string DeviceID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CurrentAddress { get; set; }
        public bool IsHasCard { get; set; }
        public string TicketGUID { get; set; }
        public string PhoneNumber { get; set; }
    }
}