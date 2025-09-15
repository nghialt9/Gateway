using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableCity)]
    public class LocationCityData : CacheData
    {
        public string CountryCode { get; set; }

        [Key]
        public string CityCode { get; set; }

        //public string CityName { get; set; }

        public string LocalName { get; set; }

        public string AreaCode { get; set; }

        public string ZipCode { get; set; }

        public int SortOrder { get; set; }

        [ForeignKey("CityCode")]
        public virtual LocationCityLinkData Link { get; set; }

        [ForeignKey("CityCode")]
        public virtual List<LocationDistrictData> Districts { get; set; }
    }
}