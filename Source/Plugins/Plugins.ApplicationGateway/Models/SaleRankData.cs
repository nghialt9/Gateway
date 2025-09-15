using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table("SaleKit_SaleRank")]
    public class SaleRankData
    {
        [Key]
        [Column(Order = 1)]
        public int YearMonth { get; set; }

        [Key]
        [Column(Order = 2)]
        public string Email { get; set; }

        public string DSM { get; set; }

        public bool IsDisable { get; set; }
    }
}