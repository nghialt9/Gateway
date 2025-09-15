using System.Collections.Generic;

namespace Plugins.EContractGateway.Models
{
    public class SavisEContractCreateRequestData : SavisBaseRequestData
    {
        public string WorkFlowCode { get; set; } = "VC_WF_CMS_CARD";
        public string OrganizationCode { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentBatch3rdId { get; set; }
        public List<SavisUserData> ListUser { get; set; } = new List<SavisUserData>();
        public List<SavisDocumentRequest> ListDocument { get; set; } = new List<SavisDocumentRequest>();
    }

    public class SavisUserData
    {
        public string UserConnectId { get; set; }
        public string UserFullName { get; set; }
        public string UserEmail { get; set; }
        public string Address { get; set; }
        public string UserPhoneNumber { get; set; }
        public string IssueDate { get; set; }
        public string IssueBy { get; set; }
        public string Birthday { get; set; }
        public string IdentityNumber { get; set; }
        public string IdentityType { get; set; }
        public int Sex { get; set; }
        public string CountryName { get; set; }
        public string DistrictName { get; set; }
        public string ProvinceName { get; set; }
    }

    public class SavisDocumentRequest
    {
        public string CustomerConnectId { get; set; }
        public string CreatedByUserConnectId { get; set; }
        public string Document3rdId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public List<string> WorkFlowUser { get; set; } = new List<string>();
        public List<MetaData> ListMetaData { get; set; } = new List<MetaData>();
        public List<MetaKeyValueData> MetaData { get; set; } = new List<MetaKeyValueData>();
    }
}