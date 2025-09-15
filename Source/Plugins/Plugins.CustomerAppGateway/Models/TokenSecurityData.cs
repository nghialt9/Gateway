using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table("SecurityToken")]
    public class TokenSecurityData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("AccountId", Order = 2)]
        public int UserID { get; set; }

        [Column("ExpiredAt")]
        public DateTime DateTimeExpire { get; set; }

        public bool Revoked { get; set; }
        public string Token { get; set; }

        public string DeviceID { get; set; }
        public string SecurityType { get; set; }
        public bool IsDisable { get; set; }
        public DateTime? DateTimeModify { get; set; }
    }
}
