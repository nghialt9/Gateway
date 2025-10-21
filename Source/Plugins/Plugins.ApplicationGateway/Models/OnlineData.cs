using System.Collections.Generic;
using Plugins.ApplicationGateway.Soap;

namespace Plugins.ApplicationGateway.Models
{
    public class OnlineData
    {
        public List<ApplicationSyncData> ListApproved { get; set; }
        public List<ApplicationSyncData> ListSenback { get; set; }
        public List<ApplicationSyncData> ListRejectCancel { get; set; }
        public CustomerSyncData CustomerSyncData { get; set; }
        public DOPApplicationSyncData ApplicationSyncData { get; set; }
    }

    public class CustomerSyncData
    {
        public string PhoneNumber { get; set; }
        public string PasswordEncypt { get; set; }
        public string AccountNumber { get; set; }
        public string Email { get; set; }
        public string IsVerifyEmail { get; set; }
        public string IsSMS { get; set; }
        public string IsLock { get; set; }
        public string CIFNumber { get; set; }
        public string IdentityNumber { get; set; }
        public string FullName { get; set; }
        public string CardNumberMask { get; set; }
        public string LoanApplicationID { get; set; }
        public string OCRDataRaw { get; set; }
    }

    public class DOPApplicationSyncData
    {
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string FullName { get; set; }
        public string Birthday { get; set; }
        public int TotalAmountDue { get; set; }
        public string AccountStatus { get; set; }
        public string CreateDate { get; set; }
        public string LastUpdateDate { get; set; }
        public string AccountNumber { get; set; }
        public string ApplicationNumber { get; set; }
    }
}
