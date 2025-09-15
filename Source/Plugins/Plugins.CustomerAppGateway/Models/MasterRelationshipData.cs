using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableRelationship)]
    public class MasterRelationshipData : CacheData
    {
        [Key]
        public int RelationshipID { get; set; }
        public string RelationshipCode { get; set; }
        public string RelationshipName { get; set; }
        public string DisplayName { get; set; }
        public bool IsDisable { get; set; }
    }
}