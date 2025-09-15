using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableMaritalStatus)]
    public class MasterMaritalData : CacheData
    {
        [Key]
        public string MaritalStatusCode { get; set; }
        public string DisplayName { get; set; }
        public bool IsDisable { get; set; }
        public int SortOrder { get; set; }
    }
}