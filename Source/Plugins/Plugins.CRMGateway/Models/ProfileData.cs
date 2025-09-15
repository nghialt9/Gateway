using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CRMGateway.Models
{
    [Table("Profile")]
    public class ProfileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int Type { get; set; }
        public string Email { get; set; }
        public string CIFNumber { get; set; }
        public Nullable<bool> IsSMS { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public System.DateTime SMSModifiedAt { get; set; }
        public Nullable<DateTime> CreatedAt { get; set; }
    }
}
