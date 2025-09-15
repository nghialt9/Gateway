using Plugins.EContractGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.EContractGateway.Models
{
    [Table(GeneralTable.TableSaleRegion)]
    public class SaleRegionData
    {
        [Key]
        public string RegionCode { get; set; }
        public string RegionName { get; set; }
        public bool IsDisable { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
    }
}
