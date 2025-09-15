namespace Plugins.CMSGateway.Models
{
    public class ApplicationData
    {
        public string ApplicationNumber { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string CardType { get; set; }
        public long ApproveLimit { get; set; }
        public decimal OverDraftAmount { get; set; }
        public int SchemeCode { get; set; }
        public long CIFNumber { get; set; }

        //Instant Card
        public bool IsNew { get; set; } = true;

        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public int Duration { get; set; }
        public string FirstName { get; set; }
        public string DirectDebitDate { get; set; }
        public string DeliveryAddress { get; set; }
        public string AddressRegion { get; set; }
        public string AddressCity { get; set; }
        public string AddressStreet { get; set; }
        public string AddressType { get; set; }
        public string CardDeliveryAddressPostalCode { get; set; }
        public string CardDeliveryAddressRegionCode { get; set; }
        public int ShiftLength { get; set; }
        public string SurName { get; set; }
        public string IdNumber { get; set; }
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
        public string CstReferenceName { get; set; }
        public string CstReferencePhoneNum { get; set; }
        public string CstIdIssuePlace { get; set; }
        public string MobileNoCnttprmc { get; set; }
        public string MobileNoCnttntfc { get; set; }
        public string PaymentParameter { get; set; }
        public string IssueDatetime { get; set; }
        public string BirthDatetime { get; set; }
        public string CstReferenceRelation { get; set; }
        public string CstCfcCompanyName { get; set; }
        public bool IsDigitalCard { get; set; }
    }
}