using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    [DataContract]
    [Table("InstalmentLoanDetail")]
    public class InstalmentLoanDetailData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long InstalmentDetailId { get; set; }

        [ForeignKey(nameof(InstalmentLoan))]
        public long InstalmentId { get; set; }

        public virtual InstalmentLoanData InstalmentLoan { get; set; }

        [DataMember]
        public string TransactionId { get; set; }

        [DataMember]
        public decimal TransactionAmount { get; set; }

        [DataMember]
        public bool IsCDA { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
    }
}
