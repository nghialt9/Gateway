using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableApplication)]
    public class ApplicationData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ApplicationID { get; set; }
        public string ApplicationGUID { get; set; }
        public string ApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public long CIFNumber { get; set; }
        public string ApplicationStage { get; set; }

        public string Comment { get; set; }
        public string Note { get; set; }
        public long ApproveLimit { get; set; }
        public int SchemeCode { get; set; }
        public string PrefixDeliveryAddress { get; set; }
        public string CardEndNumber { get; set; }
        public string CardNumber { get; set; }
        public string AccountNumber { get; set; }
        public string CardId { get; set; }

        public bool IsRegisterInsurance { get; set; }

        public string RequestID { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeSync { get; set; }
        public long DateTimeModify { get; set; }


        public string FullName { get; set; }
        public string Gender { get; set; }
        public int BirthDay { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public int IssueDate { get; set; }
        public string IssuePlace { get; set; }


        public string CompanyName { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public string JobTitle { get; set; }
        public decimal NetSalary { get; set; }
        public int YearInJob { get; set; }
        public int MonthInJob { get; set; }
        public int YearInProfession { get; set; }
        public int MonthInProfession { get; set; }


        public string EmbossingName { get; set; }
        public string CardType { get; set; }
        public string CardDeliveryAddress { get; set; }
        public int PaymentDueDate { get; set; } = 2;


        public string HomeStreet { get; set; }
        public string HomeWardCode { get; set; }
        public string HomeDistrictCode { get; set; }
        public string HomeCityCode { get; set; }

        public string AlternativeStreet { get; set; }
        public string AlternativeWardCode { get; set; }
        public string AlternativeDistrictCode { get; set; }
        public string AlternativeCityCode { get; set; }

        public string CompanyStreet { get; set; }
        public string CompanyWardCode { get; set; }
        public string CompanyDistrictCode { get; set; }
        public string CompanyCityCode { get; set; }

        public string DecisionCode { get; set; }


        [ForeignKey(nameof(ApplicationID))]
        public virtual List<ApplicationDocumentData> Documents { get; set; }

        [ForeignKey(nameof(ApplicationID))]
        public virtual List<ApplicationReferenceData> References { get; set; }

        public string IssueDatetime { get; set; }
        public string BirthDatetime { get; set; }
        public string CstReferenceName { get; set; }
        public string CstReferencePhoneNum { get; set; }
        public string CardHolderName { get; set; }
        public string DirectDebitDate { get; set; }
        public string ApprovedLimit { get; set; }
        public string CstIdIssuePlace { get; set; }
        public string AddressType { get; set; }
        public string AddressRegion { get; set; }
        public string AddressCity { get; set; }
        public string AddressStreet { get; set; }
        public string CardDeliveryAddressPostalCode { get; set; }
        public string CardDeliveryAddressRegionCode { get; set; }
        public string DeliveryAddress { get; set; }
        public string CycleStartDate { get; set; }
        public int ShiftLength { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentParameter { get; set; }
        public string SurName { get; set; }
        public string FirstName { get; set; }
        public string IdNumber { get; set; }
        public string MobileNoCnttprmc { get; set; }
        public string MobileNoCnttntfc { get; set; }
        public string RegionAdtphome { get; set; }
        public string CityAdtphome { get; set; }
        public string StreetAdtphome { get; set; }
        public string PostalCodeAdtphome { get; set; }
        public string RegionCodeAdtphome { get; set; }
        public string RegionAdtplgla { get; set; }
        public string CityAdtplgla { get; set; }
        public string StreetAdtplgla { get; set; }
        public string PostalCodeAdtplgla { get; set; }
        public string RegionCodeAdtplgla { get; set; }
        public string RegionAdtpbsna { get; set; }
        public string CityAdtpbsna { get; set; }
        public string StreetAdtpbsna { get; set; }
        public string PostalCodeAdtpbsna { get; set; }
        public string RegionCodeAdtpbsna { get; set; }
        public bool IsNew { get; set; }
        public bool IsDigitalCard { get; set; }
    }
}