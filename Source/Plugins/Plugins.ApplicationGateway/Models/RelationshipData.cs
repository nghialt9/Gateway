using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableRelationship)]
    public class RelationshipData : CacheData
    {
        [Key]
        public int RelationshipID { get; set; }
        public string RelationshipCode { get; set; }
        public string RelationshipName { get; set; }
        public string DisplayName { get; set; }

    }
}