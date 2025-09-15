using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableMaritalStatus)]
    public class MasterMaritalStatusData : CacheData
    {
        [Key]
        public string MaritalStatusCode { get; set; }
        public string DisplayName { get; set; }
        public bool IsDisable { get; set; }
        public int SortOrder { get; set; }
    }
}