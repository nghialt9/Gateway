using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableLabourContractType)]
    public class MasterLabourContractTypeData : CacheData
    {
        [Key]
        public string Display { get; set; }
        public string Value { get; set; }
        public bool IsDisable { get; set; }
    }
}
