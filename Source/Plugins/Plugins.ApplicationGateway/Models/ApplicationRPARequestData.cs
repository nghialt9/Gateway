using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationRPARequestData
    {
        public string RPATransactionID { get; set; }
        public string IdentityNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string CompanyWorkPhone { get; set; }
        public string CompanyMobilePhone { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyCity { get; set; }
        public string CorporateTaxCode { get; set; }
        public string CompanyType { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEstablishmentDate { get; set; }
        public string BusinessActivityCode { get; set; }
        public string BusinessActivity { get; set; }
        public string PersonalTaxCode_9 { get; set; }
        public string FullName_9 { get; set; }
        public string PersonalTaxCode_12 { get; set; }
        public string FullName_12 { get; set; }
        public string SocialInsuranceCode { get; set; }
        public string HealthInsuranceCode { get; set; }
        public string InsuranceIssueDate { get; set; }
        public string BranchName { get; set; }
        public string BranchWorkPhone { get; set; }
        public string BranchMobilePhone { get; set; }
        public string BranchAddress { get; set; }
        public string BranchCity { get; set; }
        public string HostName { get; set; }
        public string HostOfRelationship { get; set; }
        public string ContactInfo { get; set; }
        public string ContactInfoDetail { get; set; }
        public string Job { get; set; }
        public string Position { get; set; }
        public string ProofOfIncome { get; set; }
        public string TypeOfInsurance { get; set; }
        public string OtherInsurance { get; set; }
        public string RPADueDate { get; set; }
        public long RPARequestDate { get; set; }
        public long RPAResponseDate { get; set; }
        public string RPAStatus { get; set; }

        public string BranchCode { get; set; }
        public string UserName { get; set; }
        public string SourceChannel { get; set; }
    }
}