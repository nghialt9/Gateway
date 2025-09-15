using System;
using System.ComponentModel.DataAnnotations;
using Plugins.OTPGateway.Tables;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.OTPGateway.Models
{
    [Table(AccountTable.TableName)]
    public class AccountData
    {
        [Key]
        [Column("account_id")]
        public decimal AccountID { get; set; }

        [Column("account_number")]
        public string AccountNumber { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("currency")]
        public string Currency { get; set; }

        [Column("credit_limit")]
        public decimal CreditLimit { get; set; }

        [Column("open_date")]
        public DateTime? OpenDate { get; set; }

        [Column("close_date")]
        public DateTime? CloseDate { get; set; }

        [Column("customer_id")]
        public decimal CustomerID { get; set; }
    }
}