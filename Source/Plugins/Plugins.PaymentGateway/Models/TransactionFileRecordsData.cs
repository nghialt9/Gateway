using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.PaymentGateway.Tables;

namespace Plugins.PaymentGateway.Models
{
    [Table(CESBTable.TransactionFileRecords)]
    public class TransactionFileRecordsData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TransactionID { get; set; }

        public string AccountNumber { get; set; }
        public string DueDate { get; set; }
        public string CustomerName { get; set; }

        public string TransactionReference { get; set; }
        public string TransactionType { get; set; } = "PAYMENT";

        public decimal TransactionAmount { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal TransactionTotalAmount { get; set; }

        public int TransactionDate { get; set; }
        public long TransactionDateTime { get; set; }
        public bool TransactionStatus { get; set; }
        public string CurrencyCode { get; set; } = "704";
        
        public bool IsConfirm { get; set; }
        public string PartnerCode { get; set; }
        public string TerminalCode { get; set; } = "OFFLINE";

        public string DateTimeOriginal { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        
        public long FileID { get; set; }

        // Only use for control flow
        public string PaymentMode { get; set; }
    }
}