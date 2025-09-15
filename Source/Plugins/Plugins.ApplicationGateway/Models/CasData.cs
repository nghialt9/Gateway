using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class CasData
    {
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public int CustomerNumber { get; set; }
        public string IdNumber { get; set; }
        public string IdIssueDate { get; set; }
        public string CstIdIssuePlace { get; set; }
        public string SurName { get; set; }
        public string FirstName { get; set; }
        public string Birthday { get; set; }
        public string Gender { get; set; }
        public string AddressTypeSvap { get; set; }
        public string DeliveryAddressMobileNo { get; set; }
        public string Email { get; set; }
        public string CardDeliveryAddressRegion { get; set; }
        public string CardDeliveryAddressCity { get; set; }
        public string CardDeliveryAddressStreet { get; set; }
        public string CardDeliveryAddressPostalCode { get; set; }
        public string CardDeliveryAddressRegionCode { get; set; }
        public string CycleStartDate { get; set; }
        public string ShiftLength { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentParameterValue { get; set; }
        public string MobileNoCnttprmc { get; set; }
        public string MobileNoCnttntfc { get; set; }
        public string RegionAdtplgla { get; set; }
        public string CityAdtplgla { get; set; }
        public string StreetAdtplgla { get; set; }
        public string PostalCodeAdtplgla { get; set; }
        public string RegionCodeAdtplgla { get; set; }
        public string RegionAdtphome { get; set; }
        public string CityAdtphome { get; set; }
        public string StreetAdtphome { get; set; }
        public string PostalCodeAdtphome { get; set; }
        public string RegionCodeAdtphome { get; set; }
        public string RegionAdtpbsna { get; set; }
        public string CityAdtpbsna { get; set; }
        public string StreetAdtpbsna { get; set; }
        public string PostalCodeAdtpbsna { get; set; }
        public string RegionCodeAdtpbsna { get; set; }
    }
}
