using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.PaymentGateway.Models
{
    [DataContract]
    public class AccountInfoData
    {
        [DataMember]
        public int Code { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember(Name = "data")]
        public List<AccountInfo> Data { get; set; }
    }

    [DataContract]
    public class AccountInfo
    {
        [DataMember(Name = "account_number")]
        public string AccountNumber { get; set; }

        [DataMember(Name = "account_status")]
        public string AccountStatus { get; set; }

        [DataMember(Name = "customer_number")]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "customer_name")]
        public string CustomerName { get; set; }

        [DataMember(Name = "id_number")]
        public string IdNumber { get; set; }

        [DataMember(Name = "total_balance")]
        public decimal TotalBalance { get; set; }

        [DataMember(Name = "outstanding")]
        public decimal Outstanding { get; set; }

        [DataMember(Name = "overdraft")]
        public decimal OverDraft { get; set; }

        [DataMember(Name = "overdue")]
        public decimal OverDue { get; set; }

        [DataMember(Name = "interest")]
        public decimal Interest { get; set; }

        [DataMember(Name = "indue_interest")]
        public decimal IndueInterest { get; set; }

        [DataMember(Name = "overdue_interest")]
        public decimal OverdueInterest { get; set; }

        [DataMember(Name = "fee")]
        public decimal Free { get; set; }

        [DataMember(Name = "risk_group")]
        public int RiskGroup { get; set; }

        [DataMember(Name = "aging_period")]
        public int AgingPeriod { get; set; }

        [DataMember(Name = "aging_bucket")]
        public string AgingBucket { get; set; }

        [DataMember(Name = "id_issue_date")]
        public string IdIssueDate { get; set; }

        [DataMember(Name = "surname")]
        public string SurName { get; set; }

        [DataMember(Name = "first_name")]
        public string FirstName { get; set; }

        [DataMember(Name = "birthday")]
        public string Birthday { get; set; }

        [DataMember(Name = "gender")]
        public string Gender { get; set; }

        [DataMember(Name = "application_number")]
        public string ApplicationNumber { get; set; }

        [DataMember(Name = "shift_length")]
        public int ShiftLength { get; set; }

        [DataMember(Name = "dpp_holding")]
        public decimal DppHolding { get; set; }

        [DataMember(Name = "product_id")]
        public int ProductId { get; set; }

        [DataMember(Name = "is_fasmo_account")]
        public bool IsFasmoAccount { get; set; }

        [DataMember(Name = "CST_ID_ISSUE_PLACE")]
        public string CstIdIssuePlace { get; set; }

        [DataMember(Name = "CST_REFERENCE_NAME")]
        public string CstReferenceName { get; set; }

        [DataMember(Name = "CST_REFERENCE_RELATION")]
        public string CstReferenceRelation { get; set; }

        [DataMember(Name = "CST_REFERENCE_PHONE")]
        public string CstReferencePhone { get; set; }

        [DataMember(Name = "CST_CFC_COMPANY_NAME")]
        public string CstCfcCompanyName { get; set; }

        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "region_adtphome")]
        public string RegionAdtphome { get; set; }

        [DataMember(Name = "city_adtphome")]
        public string CityAdtphome { get; set; }

        [DataMember(Name = "street_adtphome")]
        public string StreetAdtphome { get; set; }

        [DataMember(Name = "postal_code_adtphome")]
        public string PostalCodeAdtphome { get; set; }

        [DataMember(Name = "region_code_adtphome")]
        public string RegionCodeAdtphome { get; set; }

        [DataMember(Name = "region_adtplgla")]
        public string RegionAdtplgla { get; set; }

        [DataMember(Name = "city_adtplgla")]
        public string CityAdtplgla { get; set; }

        [DataMember(Name = "street_adtplgla")]
        public string StreetAdtplgla { get; set; }

        [DataMember(Name = "postal_code_adtplgla")]
        public string PostalCodeAdtplgla { get; set; }

        [DataMember(Name = "region_code_adtplgla")]
        public string RegionCodeAdtplgla { get; set; }

        [DataMember(Name = "region_adtpbsna")]
        public string RegionAdtpbsna { get; set; }

        [DataMember(Name = "city_adtpbsna")]
        public string CityAdtpbsna { get; set; }

        [DataMember(Name = "street_adtpbsna")]
        public string StreetAdtpbsna { get; set; }

        [DataMember(Name = "postal_code_adtpbsna")]
        public string PostalCodeAdtpbsna { get; set; }

        [DataMember(Name = "region_code_adtpbsna")]
        public string RegionCodeAdtpbsna { get; set; }

        [DataMember(Name = "mobile_no_cnttprmc")]
        public string MobileNoCnttprmc { get; set; }

        [DataMember(Name = "mobile_no_cnttntfc")]
        public string MobileNoCnttntfc { get; set; }

    }
}