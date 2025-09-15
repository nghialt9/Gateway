using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableProfile)]
    public class UserProfileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("Avatar")]
        public string Avatar { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("AccountNumber")]
        public string AccountNumber { get; set; }

        [Column("CardMask")]
        public string CardMask { get; set; }

        [Column("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Column("FirstName")]
        public string FirstName { get; set; }

        [Column("LastName")]
        public string LastName { get; set; }

        [Column("Type")]
        public int Type { get; set; }

        [Column("CreatedAt")]
        public DateTime? DateTimeCreate { get; set; }

        [Column("ModifiedAt")]
        public DateTime? DateTimeModify { get; set; }
        public string IdentityNumber { get; set; }
        public int SellerType { get; set; }
    }
}