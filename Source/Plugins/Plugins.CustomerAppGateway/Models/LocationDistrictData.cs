using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableDistrict)]
    public class LocationDistrictData : CacheData
    {
        public string CountryCode { get; set; }

        public string CityCode { get; set; }

        [Key]
        public string DistrictCode { get; set; }

        //public string DistrictName { get; set; }

        public string LocalName { get; set; }

        [ForeignKey("DistrictCode")]
        public virtual LocationDistrictLinkData Link { get; set; }

        [ForeignKey("DistrictCode")]
        public virtual List<LocationWardData> Wards { get; set; }
    }
}