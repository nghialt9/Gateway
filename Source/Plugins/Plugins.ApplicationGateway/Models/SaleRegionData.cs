using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableSaleRegion)]
    public class SaleRegionData
    {
        [Key]
        public string RegionCode { get; set; }
        public string RegionName { get; set; }
        public bool IsDisable { get; set; }
    }
}