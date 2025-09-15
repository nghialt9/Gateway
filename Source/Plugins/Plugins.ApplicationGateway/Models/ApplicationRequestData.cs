using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationRequestData
    {
        public ApplicationPersonalData PersonalInfo { get; set; }
        public ApplicationCompanyData CompanyInfo { get; set; }
        public ApplicationCardData CardInfo { get; set; }
        public List<ApplicationAddressData> AddressInfo { get; set; } = new List<ApplicationAddressData>();

        public List<ApplicationReferenceRequestData> ReferenceInfo { get; set; }
            = new List<ApplicationReferenceRequestData>();

        public List<ApplicationDocumentRequestData> DocumentInfo { get; set; }
            = new List<ApplicationDocumentRequestData>();

        public string ApplicationGUID { get; set; }
        public bool IsRegisterInsurance { get; set; }
        public bool IsSupportNFC { get; set; }
        public bool IsRPALink { get; set; }
        public bool IsCCCDChip { get; set; }
        public bool IsDocumentAuto { get; set; }
        public string DeviceID { get; set; }

        public string RequestID { get; set; }
        public string ApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public int CustomerType { get; set; }

        public string UserName { get; set; }
        public string BranchCode { get; set; }
        public string SourceChannel { get; set; }
        public string PermanentFullAddress { get; set; }

        public long ApproveLimit { get; set; }
        public int SchemeCode { get; set; }
        public string CardEndNumber { get; set; }
        public string AccountNumber { get; set; }

        public string Comment { get; set; }

        public int Source{ get; set; }

        [NotMapped]
        public Guid LoanApplicationId { get; set; }

        public int Term{ get; set; }
        public bool IsNewAddress { get; set; }
    }
}