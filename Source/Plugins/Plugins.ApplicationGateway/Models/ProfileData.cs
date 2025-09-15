using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableProfile)]
    public class ProfileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Column("Type")]
        public int Type { get; set; }


        [Column("Email")]
        public string Email { get; set; }


        [Column("IsVerifyEmail")]
        public bool IsVerifyEmail { get; set; }

        [Column("CIFNumber")]
        public string CIFNumber { get; set; }

        [Column("AccountNumber")]
        public string AccountNumber { get; set; }
        
        public string IdentityNumber { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsSMS { get; set; } = true;
        public string CardMask { get; set; }
        public DateTime SMSModifiedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public bool? IsHasCard { get; set; } = false;

        public bool? IsSyncContact { get; set; } = false;
    }
}