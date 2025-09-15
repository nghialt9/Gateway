using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table("Checking_KBECOCARD")]
    public class PCBReportData
    {
        [Key]
        [Column("FIsubjectcode", Order = 1)]
        public string ApplicationNumber { get; set; }

        public string ScoreCategory { get; set; }

        public int? Status6Month { get; set; }
        public int? Status12Month { get; set; }
    }
}