using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CMSGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CMSGateway.Models
{
    [Table(GeneralTable.TableDistrict)]
    public class CMSDistrictData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string CountryCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public string CityCode { get; set; }

        [Key]
        [Column(Order = 3)]
        public string DistrictCode { get; set; }

        public string DistrictName { get; set; }

        public string LocalName { get; set; }
    }
}