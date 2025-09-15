using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableAccount)]
    public class AccountData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("AccountStatus")]
        public int AccountStatus { get; set; }

        [ForeignKey("Profile")]
        [Column("ProfileId")]
        public int ProfileID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsVerified { get; set; } = true;
        public bool IsSystemAdmin { get; set; } = false;
        public bool IsCurrentAssignee { get; set; } = false;
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }

        public virtual ProfileData Profile { get; set; }
    }
}