using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class StatementData
    {
        public int InvoiceID { get; set; }
        public string InvoiceDate { get; set; }
        public string DueDate { get; set; }
        public string OverdueDate { get; set; }
        public string PenaltyDate { get; set; }

        public string FullName { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public decimal CardLimit { get; set; }

        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }

        public decimal OverdrafBalance { get; set; }
        public decimal InterestBalance { get; set; }
        public decimal FeeBalance { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal AvailableBalance { get; set; }

        public decimal TotalWithdrawAmount { get; set; }
        public decimal TotalPaymentAmount { get; set; }
        public decimal TotalFeeAmount { get; set; }
        public decimal TotalInterestAmount { get; set; }
        public decimal TotalExpendAmount { get; set; }

        // Remove in next version
        public decimal TotalFeeAndInterestAmount { get; set; }
        public decimal TotalTransactionFeeAmount { get; set; }
        public decimal TotalOverdrafAmount { get; set; }

        public List<TransactionData> Transactions { get; set; }
    }
}