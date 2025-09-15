using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class RPACheckDomainResponseData
    {
        public string ApplicationNumber { get; set; }
        public string StreetCompanyAddress { get; set; }
        public string WardCompanyAddress { get; set; }
        public string DistrictCompanyAddress { get; set; }
        public string CityCompanyAddress { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyCity { get; set; }
        public string CorporateTaxCode { get; set; }
        public string CompanyType { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEstablishmentDate { get; set; }
        public string BusinessActivityCode { get; set; }
        public string BusinessActivity { get; set; }
        public string RegisterDate { get; set; }
        public List<string> Status { get; set; }
        public string ExpiredDate { get; set; }
        public string DomainOwner { get; set; }
        public string Domain { get; set; }
        public string CompanyExStatus { get; set; }
        public string DomainExpiredCompare { get; set; }
        public string StatusFunction { get; set; }
        public string WorkingYear { get; set; } = "0";
    }
}
