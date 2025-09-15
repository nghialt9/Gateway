using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.PaymentGateway.Models
{
    [Table("Transactions")]
    public class TransactionRequestData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TransactionID { get; set; }

        public string FullName { get; set; }
        public string AccountNumber { get; set; }
        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public string DateTimeDue { get; set; }

        public decimal TransactionAmount { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal TransactionTotalAmount { get; set; }
        public string CurrencyCode { get; set; }
        public bool IsPostFee { get; set; }

        public string TransactionReference { get; set; }
        public string TransactionNo { get; set; }
        public string TransactionStatus { get; set; }
        public string TransactionMessage { get; set; }
        public string TransactionType { get; set; }
        public string BankTransactionNo { get; set; }
        public string TerminalCode { get; set; }
        public string IPAddress { get; set; }
        public string BankCode { get; set; }

        public string PaymentType { get; set; }
        public long PaymentDate { get; set; }

        public string RequestID { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
        public long ResponseDateTime { get; set; }

        public string StateCode { get; set; }
        public string SettleCode { get; set; }
        public string SettleDescription { get; set; }
        public bool IsSettle { get; set; }

        public long DateTimeClient { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        public string TraceId { get; set; }
        public string QRType { get; set; }
        public string InvoiceNumber { get; set; }

        public decimal? OnUsFee { get; set; }
        public decimal? OffUsFee { get; set; }

        public decimal? AdditionalNumber1 { get; set; }

        public decimal? AdditionalNumber2 { get; set; }
        public string AdditionalString1 { get; set; }
        public string AdditionalString2 { get; set; }

        public bool IsDop => BankCode?.ToLower() == "dop";
    }
}
