using Plugins.EContractGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.EContractGateway.Models
{
    [Table(DisbursementTable.TableDisbursement)]
    public class CustomerDisbursementData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DisbursementID { get; set; }

        public string CIFNumber { get; set; }

        public string Status { get; set; }

        public string IdentityNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string AccountNumber { get; set; }

        public decimal AvailableLimitAmount { get; set; }
        public decimal RequestCreditAmount { get; set; }
        public int Term { get; set; }
        public string ReasonCode { get; set; }
        public string Description { get; set; }

        public string DisbursementType { get; set; }

        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankAccountName { get; set; }

        public string FaceUrl { get; set; }

        public string DocUrl { get; set; }

        public string EContractCode { get; set; }

        public long TicketID { get; set; }

        public string DeviceID { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

    }
}
