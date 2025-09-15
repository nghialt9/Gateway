using Plugins.ApplicationGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [Table(MGMTable.TableMGMRoundRobin)]
    [DataContract]
    public class MGMRoundRobinData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember] public int RoundRobinID { get; set; }
        [DataMember] public int? ImportID { get; set; }
        [DataMember] public decimal RoundRobinRate { get; set; }
        [DataMember] public string RegionCode { get; set; }
        [DataMember] public string Email { get; set; }
        [DataMember] public int Count { get; set; }
        [NotMapped] public decimal RealRoundRobinRate { get; set; }
        [NotMapped] public decimal OrderRoundRobinRate { get; set; }
    }
}
