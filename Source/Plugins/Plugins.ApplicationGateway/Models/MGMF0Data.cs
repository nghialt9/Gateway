using Plugins.ApplicationGateway.Tables;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [Table(MGMTable.TableMGMF0s)]
    [DataContract]
    public class MGMF0Data
    {
        public MGMF0Data()
        {
            MGMF1Members = new List<MGMF1Data>();
        }

        [DataMember] public string CIFNumber { get; set; }

        [DataMember] public string FullName { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember] public long MGMF0ID { get; set; }


        [DataMember] public string PhoneNumber { get; set; }

        [NotMapped] [DataMember] public string MGMCode => PhoneNumber;

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        [ForeignKey(nameof(MGMF0ID))] public ICollection<MGMF1Data> MGMF1Members { get; set; }

        [DataMember] [NotMapped] public object MGMMembers { get; set; } = new List<MGMF1Data>();
        [DataMember] public string ShareContent { get; set; }
        [DataMember] public decimal MGMBonus { get; set; }
    }
}