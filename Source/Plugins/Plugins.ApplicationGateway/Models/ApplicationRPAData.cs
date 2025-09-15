using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableRPA)]
    public class ApplicationRPAData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public string RPATransactionID { get; set; }
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public string StreetRegistionAddress { get; set; }
        public string WardRegistionAddress { get; set; }
        public string DistrictRegistionAddress { get; set; }
        public string CityRegistionAddress { get; set; }
        public string StreetCompanyAddress { get; set; }
        public string WardCompanyAddress { get; set; }
        public string DistrictCompanyAddress { get; set; }
        public string CityCompanyAddress { get; set; }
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
    }
}