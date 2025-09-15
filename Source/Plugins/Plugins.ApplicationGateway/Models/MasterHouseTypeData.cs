using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableHouseType)]
    public class MasterHouseTypeData : CacheData
    {
        [Key]
        public string Display { get; set; }
        public string Value { get; set; }
        public bool IsDisable { get; set; }
    }
}
