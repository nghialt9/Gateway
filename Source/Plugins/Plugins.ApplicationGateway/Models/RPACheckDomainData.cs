using Plugins.ApplicationGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableRPACheckDomain)]
    public class RPACheckDomainData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string ApplicationNumber { get; set; }
        public string Email { get; set; }
        public string Domain { get; set; }
        public string RegisterDate { get; set; }
        public string ExpiredDate { get; set; }
        public string DomainOwner { get; set; }
        public string Status { get; set; }
        public string CompanyTaxCode { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyProvince { get; set; }
        public string DateOfEstablishment { get; set; }
        public string CompanyType { get; set; }
        public string IndustryCode { get; set; }
        public string WorkingYear { get; set; }
        public string CompanyNameComparisonResult { get; set; }
        public string TaxCodeComparisonResult { get; set; }
        public DateTime? CreateAt { get; set; }
        public DateTime? ModifiredAt { get; set; }
        public string StatusFunction { get; set; }
    }
}
