using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CRMGateway.Models
{
    [Table("Account")]
    public class AccountData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int AccountStatus { get; set; }
        public Nullable<int> ProfileId { get; set; }
        public string UserName { get; set; }

    }
}
