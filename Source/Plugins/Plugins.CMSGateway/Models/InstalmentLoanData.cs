using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    [DataContract]
    [Table("InstalmentLoan")]
    public class InstalmentLoanData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long InstalmentId { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }

        [DataMember]
        public string TransactionRef { get; set; }

        [DataMember]
        public string CardNumber { get; set; }

        [DataMember]
        public int Amount { get; set; }

        [DataMember]
        public byte Terms { get; set; }

        [DataMember]
        public string InterestRate { get; set; }

        [DataMember]
        public int Fee { get; set; }

        [DataMember]
        public bool IsPostFile { get; set; }

        [DataMember]
        public bool IsCreateFile { get; set; }

        [DataMember]
        public string FirstInvoice { get; set; }

        [DataMember]
        public string FilePath { get; set; }

        [DataMember]
        public int InvoiceID { get; set; }

        [DataMember]
        public string InvoiceDate { get; set; }

        [DataMember]
        public decimal TotalAmountDue { get; set; }

        [DataMember]
        public string InstalmentStatus { get; set; }

        [DataMember]
        public long DateTimeCreate { get; set; }

        [DataMember]
        public long DateTimeModify { get; set; }

        // Quan hệ one-to-many với TransactionInfo
        public virtual ICollection<InstalmentLoanDetailData> InstalmentLoanDetails { get; set; }
    }
}
