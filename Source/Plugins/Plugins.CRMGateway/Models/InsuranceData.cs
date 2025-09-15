using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CRMGateway.Models
{
    [Table("CRM_Insurance")]
    public class InsuranceData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? Birthday { get; set; }
        public string IdentityCardNumber { get; set; }
        public string IdentityCardIssuedAt { get; set; }
        public DateTime? IdentityCardIssuedDate { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string RegisteredAddressCity { get; set; }
        public string RegisteredAddressDistrict { get; set; }
        public string RegisteredAddressStreet { get; set; }
        public string ResidentialAddressCity { get; set; }
        public string ResidentialAddressDistrict { get; set; }
        public string ResidentialAddressStreet { get; set; }
        public string CLC { get; set; }
        public string OTPType { get; set; }
        public string ConfirmDate { get; set; }
    }
}
