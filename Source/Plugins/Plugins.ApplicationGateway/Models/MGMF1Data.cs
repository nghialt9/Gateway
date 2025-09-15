using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    [Table(MGMTable.TableMGMF1s)]
    public class MGMF1Data
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MGMF1ID { get; set; }

        [ForeignKey(nameof(MGMF0Member))] public long MGMF0ID { get; set; }

        public virtual MGMF0Data MGMF0Member { get; set; }

        [DataMember] public string MGMCode { get; set; }

        [DataMember] public string FullName { get; set; }

        [DataMember] public string IdentityNumber { get; set; }

        [DataMember] public string PhoneNumber { get; set; }

        public string Address { get; set; }
        public long ApprovedLimit { get; set; }

        [DataMember] public int Step { get; set; } = MGMStepEnum.Created;

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        [NotMapped]
        [DataMember]
        public string DateGetShare => DateTimeCreate.ToString()
            .ToDateTime(PatternEnum.DateTime)
            .FormatDateTime("dd.MM.yyyy");

        [DataMember] [NotMapped] public bool IsRegisteredCard => Step == MGMStepEnum.Approved;
        public string Organization { get; set; }

        /// <summary>
        /// Account of CLC
        /// </summary>
        [DataMember]
        public string CLCAccount { get; set; }
        [DataMember]
        public string Reason { get; set; }

    }
}