using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableSaleManager)]
    public class SaleManagerData
    {
        [Key]
        public string Email { get; set; }
        public string FullName { get; set; }
        public string BranchCode { get; set; }
        public string DirectManager { get; set; }
        public bool IsDisable { get; set; }
    }
}