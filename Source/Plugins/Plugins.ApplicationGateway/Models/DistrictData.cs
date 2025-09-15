using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableDistrict)]
    public class DistrictData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string CountryCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public string CityCode { get; set; }

        [Key]
        [Column(Order = 3)]
        [ForeignKey("Link")]
        public string DistrictCode { get; set; }

        public string DistrictName { get; set; }

        public string LocalName { get; set; }

        public virtual DistrictLinkData Link { get; set; }
    }
}