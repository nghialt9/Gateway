using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CMSGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CMSGateway.Models
{
    [Table(GeneralTable.TableCity)]
    public class CMSCityData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string CountryCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public string CityCode { get; set; }

        public string CityName { get; set; }

        public string LocalName { get; set; }

        public string AreaCode { get; set; }

        public string ZipCode { get; set; }
    }
}