using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Plugins.CustomerAppGateway.Models
{
    public class ContactPhoneData
    {
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long ContactId { get; set; }

        public string PhoneNumber { get; set; }

        public string PhoneType { get; set; }

        public string DisplayName { get; set; }

        public string GivenName { get; set; }

        public string MiddleName { get; set; }

        public string PrefixName { get; set; }

        public string SuffixName { get; set; }

        public string FamilyName { get; set; }

        public string CompanyName { get; set; }

        public string JobTitle { get; set; }

        public long DateTimeCreate { get; set; }

        public long DateTimeModify { get; set; }
    }
}
