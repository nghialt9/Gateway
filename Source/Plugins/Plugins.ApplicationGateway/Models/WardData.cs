using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableWard)]
    public class WardData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string CountryCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public string DistrictCode { get; set; }

        [Key]
        [Column(Order = 3)]
        [ForeignKey("Link")]
        public string WardCode { get; set; }

        public string WardName { get; set; }

        public string LocalName { get; set; }

        public virtual WardLinkData Link { get; set; }
    }
}