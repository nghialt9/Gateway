using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class TicketData
    {
        public long TicketID { get; set; }
        public string RequestStatus { get; set; }
        public string Note { get; set; }
        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();
        public bool IsContractOnline { get; set; }
        public string CardStatusChange { get; set; }

        public string TicketGUID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Sex { get; set; }
        public string PermanentAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string OfficeAddress { get; set; }
        public string IDCard { get; set; }
        public string IDCardPlace { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? IDCardCreatedDate { get; set; }
        public bool? IsHasCard { get; set; }
        public long DateTimeSync { get; set; }
        public string ExternalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string CRMStatus { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public string CIFNumber { get; set; }
        public string TicketType { get; set; }
        public string DateCreate { get; set; }

    }
}