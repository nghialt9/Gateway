using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableSaleRegionCity)]
    public class SaleRegionCityData
    {
        [Key, Column(Order = 0)]
        public string RegionCode { get; set; }
        [Key, Column(Order = 1)]
        public string CityCode { get; set; }
        public SaleRegionData Region { get; set; }
        [NotMapped]
        public CityData City { get; set; }
    }
}