using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(UserAccountTable.TableAccount)]
    public class UserAccountData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("UserName")]
        public string UserName { get; set; }

        [Column("Password")]
        public string Password { get; set; }

        [Column("AccountStatus")]
        public int AccountStatus { get; set; }

        [Column("CreatedAt")]
        public DateTime DateTimeCreate { get; set; }

        [Column("CreatedBy")]
        public int? UserIDCreate { get; set; }

        [Column("IsSystemAdmin")]
        public bool IsSystemAdmin { get; set; }

        [Column("IsVerified")]
        public bool IsVerified { get; set; }

        [Column("ModifiedAt")]
        public DateTime DateTimeModify { get; set; }

        [Column("ModifiedBy")]
        public int? UserIDModify { get; set; }

        [Column("IsCurrentAssignee")]
        public bool IsCurrentAssignee { get; set; }

        [ForeignKey("Profile")]
        [Column("ProfileId")]
        public int ProfileID { get; set; }

        public virtual UserProfileData Profile { get; set; }
    }
}