using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using ServiceGateway.Core.Models;

namespace Plugins.PaymentGateway.Models
{
    [Table("Partners")]
    public class PartnerData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string PartnerCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public string TerminalCode { get; set; }

        
        public string PartnerName { get; set; }

        public string Prefix { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public decimal MinAmount { get; set; }
        public decimal FeeAmount { get; set; }
        public bool IsPostFee { get; set; }

        public bool IsDisable { get; set; }

        public override string GetPrimaryKey()
        {
            return $"{PartnerCode}_{TerminalCode}";
        }
    }
}