using Plugins.ApplicationGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(EcontractTable.TableEContracts)]
    public class EContractData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long EContractID { get; set; }

        public string CIFNumber { get; set; }
        public int Step { get; set; }
        public string State { get; set; }
        public int EContractStatus { get; set; }
        public bool IsDelete { get; set; }
    }
}
