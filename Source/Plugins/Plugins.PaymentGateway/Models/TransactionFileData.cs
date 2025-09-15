using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.PaymentGateway.Tables;

namespace Plugins.PaymentGateway.Models
{
    [Table(CESBTable.TransactionFiles)]
    public class TransactionFileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FileID { get; set; }
        public string FileName { get; set; }
        public string Source { get; set; }
        public int TransactionDate { get; set; }
        public int TotalTransactions { get; set; }
        public bool IsDisable { get; set; }
        public long DateTimeCreate { get; set; }

        public string FilePath { get; set; }
    }
}