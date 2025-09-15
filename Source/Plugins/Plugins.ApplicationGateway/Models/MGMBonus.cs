using Plugins.ApplicationGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [Table(MGMTable.TableMGMBonus)]
    [DataContract]
    public class MGMBonus
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember] public int MGMBonusID { get; set; }

        [DataMember] public int? ImportID { get; set; }

        [DataMember] public int? STT { get; set; }

        [DataMember] public string AccountNumber { get; set; }
        [DataMember] public string ApplicationNumber { get; set; }
        [DataMember] public string FullName { get; set; }
        [DataMember] public string PhoneNumber { get; set; }
        [DataMember] public string IdentityNumber { get; set; }
        [DataMember] public decimal? BonusBeforeTax { get; set; }
        [DataMember] public decimal? Tax { get; set; }
        [DataMember] public decimal BonusAfterTax { get; set; }
        [DataMember] public int? Region { get; set; }
    }
}
