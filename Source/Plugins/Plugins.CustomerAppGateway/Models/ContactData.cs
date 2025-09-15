using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    public class ContactData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ContactId { get; set; }

        public string PhoneNumber { get; set; }

        public string ContactIdentifier { get; set; }

        public long DateTimeCreate { get; set; }

        public long DateTimeModify { get; set; }
        [ForeignKey(nameof(ContactId))]
        public List<ContactPhoneData> Phones { get; set; } = new List<ContactPhoneData>();
    }
}